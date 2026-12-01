using System.Net;

namespace ProtocolLatencyAnalyzer.Core;

public sealed record TcpConnectRequest(
    string? SourceAdapterId = null,
    string? SourceAddress = null,
    string? DestinationAddress = null,
    int? DestinationPort = null,
    int TimeoutMilliseconds = 3000);

public enum TcpConnectOutcome
{
    InvalidRequest, Busy, SourceInventoryUnavailable, SourceUnavailable, Success,
    Cancelled, TimedOut, ConnectionRefused, NetworkUnreachable, HostUnreachable,
    AccessDenied, SocketError, InternalError
}

public enum TcpTimeoutOrigin { None, Application, OperatingSystem }

public sealed record TcpEndpoint(string Address, int Port);

public sealed record TcpConnectEvidence(TcpEndpoint? LocalEndpoint, TcpEndpoint? RemoteEndpoint);

public sealed record TcpConnectResult(
    Guid OperationId,
    TcpConnectRequest? Request,
    TcpConnectOutcome Outcome,
    DateTimeOffset StartedUtc,
    DateTimeOffset CompletedUtc,
    TimeSpan? ConnectDuration,
    TimeSpan? AttemptElapsed,
    TcpEndpoint? LocalEndpoint,
    TcpEndpoint? RemoteEndpoint,
    TcpTimeoutOrigin TimeoutOrigin,
    int? SocketErrorCode,
    string Diagnostic)
{
    public string EgressQualification => "egress interface unverified";
    public string? CleanupDiagnostic { get; init; }
}

/// <summary>Creates and binds one owned socket. It must not connect until ConnectAsync is called.</summary>
public interface ITcpConnectTransport
{
    IConnectAttempt CreateAttempt(IPAddress sourceAddress, IPEndPoint destination);
}

/// <summary>
/// ConnectAsync is invoked once. Abort must close the owned socket; DisposeAsync must
/// observe its eventual completion. Neither an abandoned wait nor cancellation proves quiescence.
/// </summary>
public interface IConnectAttempt : IAsyncDisposable
{
    Task<TcpConnectEvidence> ConnectAsync(CancellationToken cancellationToken);
    void Abort();
}
