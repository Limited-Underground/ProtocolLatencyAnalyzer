using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security;
using ProtocolLatencyAnalyzer.Core;

namespace ProtocolLatencyAnalyzer.Infrastructure;

/// <summary>Headless, explicit, one-attempt TCP executor. No persistence or UI side effects.</summary>
public sealed class TcpConnectProbe
{
    private readonly ITcpConnectTransport transport;
    private readonly Func<CancellationToken, Task<IReadOnlyList<EthernetInterfaceInfo>>> inventory;
    private readonly TimeProvider time;
    private int busy;

    public TcpConnectProbe(ITcpConnectTransport? transport = null,
        Func<CancellationToken, Task<IReadOnlyList<EthernetInterfaceInfo>>>? inventory = null,
        TimeProvider? timeProvider = null)
    {
        this.transport = transport ?? new SocketTcpConnectTransport();
        this.inventory = inventory ?? (_ => Task.Run<IReadOnlyList<EthernetInterfaceInfo>>(
            () => new EthernetInterfaceProvider().GetInterfaces()));
        time = timeProvider ?? TimeProvider.System;
    }

    public bool IsBusy => Volatile.Read(ref busy) != 0;

    public async Task<TcpConnectResult> RunAsync(TcpConnectRequest? request, CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        var startedUtc = time.GetUtcNow();
        TcpConnectResult Result(TcpConnectOutcome outcome, TimeSpan? elapsed = null,
            TcpConnectEvidence? evidence = null, TcpTimeoutOrigin timeoutOrigin = TcpTimeoutOrigin.None,
            int? socketCode = null, string? diagnostic = null) => new(operationId, request, outcome,
                startedUtc, time.GetUtcNow(), outcome == TcpConnectOutcome.Success ? elapsed : null,
                elapsed, evidence?.LocalEndpoint, evidence?.RemoteEndpoint, timeoutOrigin, socketCode,
                diagnostic ?? outcome.ToString());

        // Reject before inventory/socket work, with invalid-input precedence over pre-cancellation.
        if (!ValidRequest(request, out var source, out var destination)) return Result(TcpConnectOutcome.InvalidRequest);
        if (cancellationToken.IsCancellationRequested) return Result(TcpConnectOutcome.Cancelled);
        if (Interlocked.CompareExchange(ref busy, 1, 0) != 0) return Result(TcpConnectOutcome.Busy);
        var cleanupFailed = false;
        try
        {
            IReadOnlyList<EthernetInterfaceInfo> adapters;
            try { adapters = await inventory(cancellationToken).ConfigureAwait(false); }
            catch (Exception)
            {
                return Result(cancellationToken.IsCancellationRequested ? TcpConnectOutcome.Cancelled : TcpConnectOutcome.SourceInventoryUnavailable);
            }
            // A native inventory query may not support cancellation. Await its real completion and
            // retain Busy, then suppress all transmission when the caller has canceled in the meantime.
            if (cancellationToken.IsCancellationRequested) return Result(TcpConnectOutcome.Cancelled);
            var matches = adapters?.Where(a => a is not null && a.Id == request!.SourceAdapterId).ToArray();
            if (matches is not { Length: 1 } || matches[0].OperationalStatus != "Up"
                || matches[0].Addresses is null || !matches[0].Addresses.Contains(request!.SourceAddress, StringComparer.Ordinal))
                return Result(TcpConnectOutcome.SourceUnavailable);

            IConnectAttempt attempt;
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                attempt = transport.CreateAttempt(source!, destination!);
            }
            catch (Exception error)
            {
                if (cancellationToken.IsCancellationRequested) return Result(TcpConnectOutcome.Cancelled);
                var classified = Classify(error);
                return Result(classified.Outcome, timeoutOrigin: classified.TimeoutOrigin, socketCode: classified.Code);
            }

            Task<TcpConnectEvidence>? connection = null;
            TcpConnectResult selected;
            try
            {
                if (cancellationToken.IsCancellationRequested) selected = Result(TcpConnectOutcome.Cancelled);
                else
                {
                    using var deadlineCancellation = new CancellationTokenSource();
                    using var attemptCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    var callerCancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    using var registration = cancellationToken.Register(() => callerCancelled.TrySetResult());
                    var timeout = TimeSpan.FromMilliseconds(request!.TimeoutMilliseconds);
                    // Set up the deadline at the connect boundary. No time spent synchronously
                    // inside ConnectAsync can move this deadline later.
                    var connectStart = time.GetTimestamp();
                    var deadline = Task.Delay(timeout, time, deadlineCancellation.Token);
                    try
                    {
                        try { connection = attempt.ConnectAsync(attemptCancellation.Token); }
                        catch (Exception error) { connection = Task.FromException<TcpConnectEvidence>(error); }
                        await Task.WhenAny(connection, deadline, callerCancelled.Task).ConfigureAwait(false);
                        var elapsed = time.GetElapsedTime(connectStart);
                        if (cancellationToken.IsCancellationRequested)
                            selected = Result(TcpConnectOutcome.Cancelled, elapsed);
                        else if (elapsed >= timeout)
                            selected = Result(TcpConnectOutcome.TimedOut, elapsed, timeoutOrigin: TcpTimeoutOrigin.Application);
                        else
                        {
                            try
                            {
                                var evidence = await connection.ConfigureAwait(false);
                                selected = ValidEvidence(evidence, source!, destination!)
                                    ? Result(TcpConnectOutcome.Success, elapsed, evidence)
                                    : Result(TcpConnectOutcome.InternalError, elapsed, evidence, diagnostic: "EndpointEvidenceUnavailable");
                            }
                            catch (Exception error)
                            {
                                var classified = Classify(error);
                                selected = Result(classified.Outcome, elapsed, timeoutOrigin: classified.TimeoutOrigin, socketCode: classified.Code);
                            }
                        }

                        // Freeze the terminal outcome before cleanup. A late success cannot replace
                        // it. Always try Abort even if an injected cancellation callback fails.
                        if (selected.Outcome is TcpConnectOutcome.Cancelled or TcpConnectOutcome.TimedOut)
                        {
                            try { attemptCancellation.Cancel(); }
                            catch (Exception) { cleanupFailed = true; }
                            try { attempt.Abort(); }
                            catch (Exception) { cleanupFailed = true; }
                        }
                    }
                    finally { await deadlineCancellation.CancelAsync().ConfigureAwait(false); }
                }
            }
            finally
            {
                // Do not release Busy until the actual operation and disposal are quiescent.
                if (connection is not null)
                {
                    try { await connection.ConfigureAwait(false); }
                    catch (Exception) { /* All late faults are observed without changing the selected result. */ }
                }
                try { await attempt.DisposeAsync().ConfigureAwait(false); }
                catch (Exception) { cleanupFailed = true; }
            }
            return cleanupFailed ? selected with { CleanupDiagnostic = "CleanupFailedExecutorUnavailable" } : selected;
        }
        finally
        {
            // A failed cleanup cannot prove that this executor can safely own another socket.
            if (!cleanupFailed) Volatile.Write(ref busy, 0);
        }
    }

    private static bool ValidRequest(TcpConnectRequest? request, out IPAddress? source, out IPEndPoint? destination)
    {
        source = null;
        destination = null;
        if (request is null || string.IsNullOrWhiteSpace(request.SourceAdapterId) || request.SourceAdapterId.Length > 512
            || request.TimeoutMilliseconds is < 100 or > 10000 || request.DestinationPort is not (>= 1 and <= 65535)
            || !TryAddress(request.SourceAddress, out source) || !TryAddress(request.DestinationAddress, out var target)) return false;
        destination = new(target!, request.DestinationPort.Value);
        return true;
    }

    private static bool TryAddress(string? text, out IPAddress? address)
    {
        address = null;
        if (text is null || text.Length is < 7 or > 15) return false;
        var parts = text.Split('.');
        if (parts.Length != 4) return false;
        var bytes = new byte[4];
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (part.Length is < 1 or > 3 || (part.Length > 1 && part[0] == '0') || part.Any(c => c is < '0' or > '9')
                || !byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out bytes[i])) return false;
        }
        if (bytes[0] is 0 or >= 224) return false;
        address = new(bytes);
        return true;
    }

    private static bool ValidEvidence(TcpConnectEvidence? evidence, IPAddress source, IPEndPoint destination) =>
        evidence?.LocalEndpoint is { Port: >= 1 and <= 65535 } local
        && evidence.RemoteEndpoint is { } remote
        && string.Equals(local.Address, source.ToString(), StringComparison.Ordinal)
        && string.Equals(remote.Address, destination.Address.ToString(), StringComparison.Ordinal)
        && remote.Port == destination.Port;

    private static (TcpConnectOutcome Outcome, TcpTimeoutOrigin TimeoutOrigin, int? Code) Classify(Exception error)
    {
        if (error is SocketException socket)
        {
            var outcome = socket.SocketErrorCode switch
            {
                SocketError.AddressNotAvailable => TcpConnectOutcome.SourceUnavailable,
                SocketError.ConnectionRefused => TcpConnectOutcome.ConnectionRefused,
                SocketError.NetworkUnreachable => TcpConnectOutcome.NetworkUnreachable,
                SocketError.HostUnreachable => TcpConnectOutcome.HostUnreachable,
                SocketError.AccessDenied => TcpConnectOutcome.AccessDenied,
                SocketError.TimedOut => TcpConnectOutcome.TimedOut,
                _ => TcpConnectOutcome.SocketError
            };
            return (outcome, socket.SocketErrorCode == SocketError.TimedOut ? TcpTimeoutOrigin.OperatingSystem : TcpTimeoutOrigin.None,
                (int)socket.SocketErrorCode);
        }
        return (error is UnauthorizedAccessException or SecurityException ? TcpConnectOutcome.AccessDenied : TcpConnectOutcome.InternalError,
            TcpTimeoutOrigin.None, null);
    }
}
