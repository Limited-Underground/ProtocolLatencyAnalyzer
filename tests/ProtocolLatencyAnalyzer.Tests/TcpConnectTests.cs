using System.Net;
using System.Net.Sockets;
using ProtocolLatencyAnalyzer.Core;
using ProtocolLatencyAnalyzer.Infrastructure;

internal static class TcpConnectTests
{
    private static readonly TcpConnectRequest Request = new("fixture-ethernet", "192.0.2.10", "192.0.2.20", 443);
    private static readonly TcpConnectEvidence Evidence = new(new("192.0.2.10", 49152), new("192.0.2.20", 443));
    private static IReadOnlyList<EthernetInterfaceInfo> Inventory(string status = "Up", string address = "192.0.2.10", string id = "fixture-ethernet")
        => [new(id, "Synthetic Ethernet fixture", status, 1_000_000_000, [address])];

    public static async Task<int> RunDeterministicAsync()
    {
        int passed = 0;
        void Check(bool condition, string description)
        {
            if (!condition) throw new InvalidOperationException("TCP fixture failed: " + description);
            Console.WriteLine("PASS TCP " + description);
            passed++;
        }
        void NoTiming(TcpConnectResult result, string description)
            => Check(result.ConnectDuration is null && result.AttemptElapsed is null, description);
        var fixture = new Fixture();
        Check(fixture.InventoryCalls == 0 && fixture.Transport.Created == 0 && !fixture.Probe.IsBusy,
            "construction performs no inventory or socket operation");
        Check(new TcpConnectRequest().DestinationAddress is null && new TcpConnectRequest().DestinationPort is null
            && new TcpConnectRequest().TimeoutMilliseconds == 3000, "unset endpoint and 3000ms defaults");

        foreach (string? destination in new string?[] { null, "", "localhost", "https://192.0.2.20", "192.0.2.0/24", "192.0.2.1-4",
            "192.0.2.1,192.0.2.2", "::1", "127.1", "0x7f000001", "0177.0.0.1", "192.000.2.20", "0.0.0.0", "0.1.2.3",
            "224.0.0.1", "239.255.255.255", "240.0.0.1", "255.255.255.255", "192.0.2.256", " 192.0.2.20", "192.0.2.20 " })
        {
            var result = await fixture.Probe.RunAsync(Request with { DestinationAddress = destination });
            Check(result.Outcome == TcpConnectOutcome.InvalidRequest && fixture.InventoryCalls == 0 && fixture.Transport.Created == 0,
                "reject invalid destination before inventory/socket: " + (destination ?? "<null>"));
            NoTiming(result, "invalid destination has no timing");
        }
        foreach (int? port in new int?[] { null, -1, 0, 65536 })
            Check((await fixture.Probe.RunAsync(Request with { DestinationPort = port })).Outcome == TcpConnectOutcome.InvalidRequest
                && fixture.InventoryCalls == 0 && fixture.Transport.Created == 0, "reject absent/out-of-range port before I/O");
        foreach (int timeout in new[] { 99, 10001 })
            Check((await fixture.Probe.RunAsync(Request with { TimeoutMilliseconds = timeout })).Outcome == TcpConnectOutcome.InvalidRequest
                && fixture.InventoryCalls == 0 && fixture.Transport.Created == 0, "reject out-of-range timeout before I/O");
        foreach (var invalidSource in new[] { Request with { SourceAdapterId = null }, Request with { SourceAdapterId = "" },
            Request with { SourceAddress = null }, Request with { SourceAddress = "" }, Request with { SourceAddress = "0.0.0.0" },
            Request with { SourceAddress = "localhost" }, Request with { SourceAddress = "192.000.2.10" } })
            Check((await fixture.Probe.RunAsync(invalidSource)).Outcome == TcpConnectOutcome.InvalidRequest
                && fixture.InventoryCalls == 0 && fixture.Transport.Created == 0, "reject missing/invalid explicit source before I/O");
        Check((await fixture.Probe.RunAsync(null)).Outcome == TcpConnectOutcome.InvalidRequest, "null request rejected");

        foreach (var (port, timeout) in new[] { (1, 100), (65535, 10000) })
        {
            var boundary = new Fixture();
            boundary.Attempt.Connect = _ => Task.FromResult(Evidence with { RemoteEndpoint = new("192.0.2.20", port) });
            var result = await boundary.Probe.RunAsync(Request with { DestinationPort = port, TimeoutMilliseconds = timeout });
            Check(result.Outcome == TcpConnectOutcome.Success && boundary.Transport.Created == 1, "accept port and timeout boundary");
        }

        using (var canceled = new CancellationTokenSource())
        {
            canceled.Cancel();
            var result = await fixture.Probe.RunAsync(Request, canceled.Token);
            Check(result.Outcome == TcpConnectOutcome.Cancelled && fixture.InventoryCalls == 0 && fixture.Transport.Created == 0,
                "pre-canceled valid request has no I/O");
            NoTiming(result, "pre-canceled request has no timing");
            Check((await fixture.Probe.RunAsync(new TcpConnectRequest(), canceled.Token)).Outcome == TcpConnectOutcome.InvalidRequest,
                "invalid request takes precedence over pre-cancellation");
        }

        foreach (var inventory in new[] { Array.Empty<EthernetInterfaceInfo>(), Inventory("Down"), Inventory(address: "192.0.2.11"), Inventory(id: "other") })
        {
            var source = new Fixture { Inventory = _ => Task.FromResult<IReadOnlyList<EthernetInterfaceInfo>>(inventory) };
            var result = await source.Probe.RunAsync(Request);
            Check(result.Outcome == TcpConnectOutcome.SourceUnavailable && source.Transport.Created == 0,
                "missing/down/mismatched source never falls back");
            NoTiming(result, "source rejection has no timing");
        }
        var unavailable = new Fixture { Inventory = _ => Task.FromException<IReadOnlyList<EthernetInterfaceInfo>>(new IOException("fixture-secret")) };
        var inventoryError = await unavailable.Probe.RunAsync(Request);
        Check(inventoryError.Outcome == TcpConnectOutcome.SourceInventoryUnavailable && unavailable.Transport.Created == 0
            && !inventoryError.Diagnostic.Contains("fixture-secret", StringComparison.Ordinal), "inventory error fixed and no socket");
        var duplicateSource = new Fixture { Inventory = _ => Task.FromResult<IReadOnlyList<EthernetInterfaceInfo>>([Inventory()[0], Inventory()[0]]) };
        Check((await duplicateSource.Probe.RunAsync(Request)).Outcome == TcpConnectOutcome.SourceUnavailable
            && duplicateSource.Transport.Created == 0, "duplicate selected adapter identity never silently substituted");
        using (var cancellation = new CancellationTokenSource())
        {
            var canceledBind = new Fixture();
            canceledBind.Transport.BeforeCreate = cancellation.Cancel;
            var result = await canceledBind.Probe.RunAsync(Request, cancellation.Token);
            Check(result.Outcome == TcpConnectOutcome.Cancelled && canceledBind.Attempt.ConnectCalls == 0
                && canceledBind.Attempt.DisposeCalls == 1, "cancellation during bind disposes attempt before any connect");
            NoTiming(result, "canceled bind has no connect timing");
        }

        foreach (bool lateFault in new[] { false, true })
        {
            var pendingInventory = NewCompletion<IReadOnlyList<EthernetInterfaceInfo>>();
            var pending = new Fixture { Inventory = _ => pendingInventory.Task };
            using var cancellation = new CancellationTokenSource();
            var run = pending.Probe.RunAsync(Request, cancellation.Token);
            Check(pending.Probe.IsBusy, "pending inventory holds busy guard");
            cancellation.Cancel();
            var busy = await pending.Probe.RunAsync(Request);
            Check(busy.Outcome == TcpConnectOutcome.Busy && pending.InventoryCalls == 1 && pending.Transport.Created == 0,
                "canceling uncancellable inventory does not permit new query/socket");
            NoTiming(busy, "busy rejection has no timing");
            Check(!run.IsCompleted && pending.Probe.IsBusy, "operation waits for inventory quiescence");
            if (lateFault) pendingInventory.SetException(new IOException("late-inventory-secret")); else pendingInventory.SetResult(Inventory());
            var result = await Watch(run);
            Check(result.Outcome == TcpConnectOutcome.Cancelled && pending.Transport.Created == 0 && !pending.Probe.IsBusy,
                "late inventory success/fault after cancel cannot start a socket");
            NoTiming(result, "inventory cancellation has no connect timing");
        }

        var timed = new Fixture();
        timed.Inventory = _ => { timed.Clock.Advance(TimeSpan.FromSeconds(9)); return Task.FromResult(Inventory()); };
        timed.Transport.BeforeCreate = () => timed.Clock.Advance(TimeSpan.FromSeconds(7));
        timed.Attempt.Connect = _ =>
        {
            timed.Clock.Advance(TimeSpan.FromMilliseconds(12));
            timed.Clock.JumpUtc(TimeSpan.FromDays(-2));
            return Task.FromResult(Evidence);
        };
        var measured = await timed.Probe.RunAsync(Request);
        Check(measured.Outcome == TcpConnectOutcome.Success && measured.ConnectDuration == TimeSpan.FromMilliseconds(12)
            && measured.AttemptElapsed == TimeSpan.FromMilliseconds(12), "12ms monotonic timing excludes inventory/bind and UTC jump");
        Check(measured.CompletedUtc < measured.StartedUtc && measured.OperationId != Guid.Empty && measured.Request == Request,
            "UTC context independent from immutable operation identity/request");
        Check(measured.LocalEndpoint == Evidence.LocalEndpoint && measured.RemoteEndpoint == Evidence.RemoteEndpoint
            && measured.EgressQualification == "egress interface unverified", "observed endpoints retained with egress qualification");
        Check(timed.Transport.Source?.Equals(IPAddress.Parse("192.0.2.10")) == true
            && timed.Transport.Destination?.Equals(new IPEndPoint(IPAddress.Parse("192.0.2.20"), 443)) == true,
            "explicit source and exact numeric target passed to transport");
        Check(timed.Attempt.ConnectCalls == 1 && timed.Attempt.DisposeCalls == 1 && !timed.Probe.IsBusy, "one attempt and settled disposal");

        foreach (int elapsed in new[] { 99, 100, 101 })
        {
            var boundary = new Fixture();
            boundary.Attempt.Connect = _ => { boundary.Clock.Advance(TimeSpan.FromMilliseconds(elapsed)); return Task.FromResult(Evidence); };
            var result = await boundary.Probe.RunAsync(Request with { TimeoutMilliseconds = 100 });
            Check(result.Outcome == (elapsed < 100 ? TcpConnectOutcome.Success : TcpConnectOutcome.TimedOut), "deadline just-before/exact/after boundary");
            Check(result.TimeoutOrigin == (elapsed < 100 ? TcpTimeoutOrigin.None : TcpTimeoutOrigin.Application), "deadline origin is explicit");
            Check((elapsed < 100) == result.ConnectDuration.HasValue && result.AttemptElapsed.HasValue,
                "deadline failure has attempt duration but no successful connect metric");
        }
        {
            var completion = NewCompletion<TcpConnectEvidence>();
            var aborted = NewCompletion<bool>();
            var exhausted = new Fixture();
            exhausted.Attempt.Connect = _ => { exhausted.Clock.Advance(TimeSpan.FromMilliseconds(100)); return completion.Task; };
            exhausted.Attempt.OnAbort = () => aborted.TrySetResult(true);
            var run = exhausted.Probe.RunAsync(Request with { TimeoutMilliseconds = 100 });
            await Watch(aborted.Task);
            Check(exhausted.Attempt.AbortCalls == 1 && exhausted.Probe.IsBusy && !run.IsCompleted,
                "synchronous connect setup exhausting deadline aborts without a second timeout budget");
            completion.SetResult(Evidence);
            var result = await Watch(run);
            Check(result.Outcome == TcpConnectOutcome.TimedOut && result.TimeoutOrigin == TcpTimeoutOrigin.Application
                && result.AttemptElapsed == TimeSpan.FromMilliseconds(100) && result.ConnectDuration is null,
                "late completion after synchronous setup cannot replace deadline timeout");
        }

        foreach (bool alsoDeadline in new[] { false, true })
        {
            var cancellationFixture = new Fixture();
            using var cancellation = new CancellationTokenSource();
            cancellationFixture.Attempt.Connect = _ =>
            {
                cancellation.Cancel();
                if (alsoDeadline) cancellationFixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
                return Task.FromResult(Evidence);
            };
            var result = await cancellationFixture.Probe.RunAsync(Request with { TimeoutMilliseconds = 100 }, cancellation.Token);
            Check(result.Outcome == TcpConnectOutcome.Cancelled && result.ConnectDuration is null,
                "caller cancellation wins socket success and simultaneous deadline");
        }

        var cases = new (SocketError Code, TcpConnectOutcome Outcome)[]
        {
            (SocketError.ConnectionRefused, TcpConnectOutcome.ConnectionRefused), (SocketError.NetworkUnreachable, TcpConnectOutcome.NetworkUnreachable),
            (SocketError.HostUnreachable, TcpConnectOutcome.HostUnreachable), (SocketError.AccessDenied, TcpConnectOutcome.AccessDenied),
            (SocketError.AddressNotAvailable, TcpConnectOutcome.SourceUnavailable), (SocketError.TimedOut, TcpConnectOutcome.TimedOut),
            (SocketError.OperationAborted, TcpConnectOutcome.SocketError), (SocketError.Interrupted, TcpConnectOutcome.SocketError),
            (SocketError.ConnectionReset, TcpConnectOutcome.SocketError)
        };
        foreach (var (code, expected) in cases)
        {
            var failure = new Fixture();
            failure.Attempt.Connect = _ => { failure.Clock.Advance(TimeSpan.FromMilliseconds(5)); return Task.FromException<TcpConnectEvidence>(new SocketException((int)code)); };
            var result = await failure.Probe.RunAsync(Request);
            Check(result.Outcome == expected && result.SocketErrorCode == (int)code, "socket error maps explicitly: " + code);
            Check(result.ConnectDuration is null && result.AttemptElapsed == TimeSpan.FromMilliseconds(5), "socket failure has attempt elapsed only");
            Check(result.LocalEndpoint is null && result.RemoteEndpoint is null, "failure does not fabricate observed endpoints");
            Check(result.TimeoutOrigin == (code == SocketError.TimedOut ? TcpTimeoutOrigin.OperatingSystem : TcpTimeoutOrigin.None),
                "OS timeout origin distinguished from application deadline");
        }
        foreach (Exception error in new Exception[] { new UnauthorizedAccessException("private-access"), new System.Security.SecurityException("private-security"),
            new IOException("private-unexpected") })
        {
            var failure = new Fixture();
            failure.Attempt.Connect = _ => Task.FromException<TcpConnectEvidence>(error);
            var result = await failure.Probe.RunAsync(Request);
            Check(result.Outcome == (error is IOException ? TcpConnectOutcome.InternalError : TcpConnectOutcome.AccessDenied)
                && !result.Diagnostic.Contains("private", StringComparison.Ordinal), "recognized access and unexpected failures use fixed diagnostics");
        }
        var syncFailure = new Fixture();
        syncFailure.Attempt.Connect = _ => throw new IOException("private-sync-evidence-failure");
        var syncResult = await syncFailure.Probe.RunAsync(Request);
        Check(syncResult.Outcome == TcpConnectOutcome.InternalError && syncResult.AttemptElapsed.HasValue
            && syncResult.ConnectDuration is null && syncFailure.Attempt.DisposeCalls == 1
            && !syncResult.Diagnostic.Contains("private", StringComparison.Ordinal), "synchronous connect/evidence failure is sanitized and disposed");
        var bindFailure = new Fixture();
        bindFailure.Transport.CreateError = new SocketException((int)SocketError.AddressNotAvailable);
        var bindResult = await bindFailure.Probe.RunAsync(Request);
        Check(bindResult.Outcome == TcpConnectOutcome.SourceUnavailable && bindFailure.Attempt.ConnectCalls == 0, "disappearing bind address never falls back");
        NoTiming(bindResult, "bind failure excluded from connect timing");

        foreach (var evidence in new[] { new TcpConnectEvidence(null, Evidence.RemoteEndpoint), new TcpConnectEvidence(Evidence.LocalEndpoint, null),
            Evidence with { LocalEndpoint = new("192.0.2.11", 49152) }, Evidence with { LocalEndpoint = new("192.0.2.10", 0) },
            Evidence with { RemoteEndpoint = new("192.0.2.21", 443) }, Evidence with { RemoteEndpoint = new("192.0.2.20", 444) } })
        {
            var wrong = new Fixture();
            wrong.Attempt.Connect = _ => Task.FromResult(evidence);
            var result = await wrong.Probe.RunAsync(Request);
            Check(result.Outcome == TcpConnectOutcome.InternalError && result.ConnectDuration is null
                && result.Diagnostic == "EndpointEvidenceUnavailable" && result.SocketErrorCode is null,
                "missing or contradictory endpoint evidence never qualifies as success");
        }

        // The outcome is selected before abort/cleanup; a deliberately late result must not replace it.
        foreach (bool cancel in new[] { false, true })
        foreach (bool lateFault in new[] { false, true })
        {
            var completion = NewCompletion<TcpConnectEvidence>();
            var aborted = NewCompletion<bool>();
            var cleanup = NewCompletion<bool>();
            var pending = new Fixture();
            pending.Attempt.Connect = _ => completion.Task;
            pending.Attempt.OnAbort = () => aborted.TrySetResult(true);
            pending.Attempt.Cleanup = cleanup.Task;
            using var cancellation = new CancellationTokenSource();
            var run = pending.Probe.RunAsync(Request with { TimeoutMilliseconds = 100 }, cancellation.Token);
            Check(pending.Attempt.ConnectCalls == 1 && pending.Probe.IsBusy, "single pending connect owns executor");
            if (cancel) cancellation.Cancel(); else pending.Clock.Advance(TimeSpan.FromMilliseconds(100));
            await Watch(aborted.Task);
            Check(pending.Attempt.AbortCalls == 1 && !run.IsCompleted, "terminal cancel/deadline aborts socket and awaits completion");
            Check((await pending.Probe.RunAsync(Request)).Outcome == TcpConnectOutcome.Busy && pending.Transport.Created == 1,
                "no second socket while aborted connect is outstanding");
            if (lateFault) completion.SetException(new SocketException((int)SocketError.OperationAborted)); else completion.SetResult(Evidence);
            await Watch(pending.Attempt.Disposing.Task);
            Check(!run.IsCompleted && pending.Probe.IsBusy && (await pending.Probe.RunAsync(Request)).Outcome == TcpConnectOutcome.Busy,
                "disposal quiescence retains busy guard");
            cleanup.SetResult(true);
            var result = await Watch(run);
            Check(result.Outcome == (cancel ? TcpConnectOutcome.Cancelled : TcpConnectOutcome.TimedOut) && result.ConnectDuration is null,
                "late success/fault cannot replace frozen terminal outcome");
            Check(pending.Attempt.DisposeCalls == 1 && !pending.Probe.IsBusy, "cleanup settles once and releases executor");
            var nextAttempt = new FakeAttempt();
            pending.Transport.Next = () => nextAttempt;
            var next = await pending.Probe.RunAsync(Request);
            Check(next.Outcome == TcpConnectOutcome.Success && pending.Transport.Created == 2 && nextAttempt.ConnectCalls == 1
                && next.OperationId != result.OperationId, "next explicit operation uses fresh socket and identity");
        }
        {
            var completion = NewCompletion<TcpConnectEvidence>();
            var abortObserved = NewCompletion<bool>();
            var abortFailure = new Fixture();
            abortFailure.Attempt.Connect = _ => completion.Task;
            abortFailure.Attempt.OnAbort = () => { abortObserved.TrySetResult(true); throw new IOException("private-abort-failure"); };
            using var cancellation = new CancellationTokenSource();
            var run = abortFailure.Probe.RunAsync(Request, cancellation.Token);
            cancellation.Cancel();
            await Watch(abortObserved.Task);
            Check(!run.IsCompleted && abortFailure.Probe.IsBusy, "abort exception still awaits actual connection quiescence");
            completion.SetException(new SocketException((int)SocketError.OperationAborted));
            var result = await Watch(run);
            Check(result.Outcome == TcpConnectOutcome.Cancelled && result.CleanupDiagnostic == "CleanupFailedExecutorUnavailable"
                && abortFailure.Probe.IsBusy && abortFailure.Attempt.DisposeCalls == 1,
                "abort exception preserves cancellation and conservatively disables executor");
            Check((await abortFailure.Probe.RunAsync(Request)).Outcome == TcpConnectOutcome.Busy && abortFailure.Transport.Created == 1,
                "failed cleanup executor never creates replacement socket");
        }
        {
            var disposeFailure = new Fixture();
            disposeFailure.Attempt.DisposeError = new IOException("private-dispose-failure");
            var result = await disposeFailure.Probe.RunAsync(Request);
            Check(result.Outcome == TcpConnectOutcome.Success && result.CleanupDiagnostic == "CleanupFailedExecutorUnavailable"
                && disposeFailure.Probe.IsBusy && !result.CleanupDiagnostic.Contains("private", StringComparison.Ordinal),
                "disposal exception preserves selected result and fixed cleanup diagnostic");
            Check((await disposeFailure.Probe.RunAsync(Request)).Outcome == TcpConnectOutcome.Busy && disposeFailure.Transport.Created == 1,
                "unproved disposal keeps executor unavailable");
        }
        Console.WriteLine($"{passed} deterministic TCP checks passed. Synthetic fixtures only; no socket or network I/O.");
        return passed;
    }

    public static async Task<int> RunLoopbackAsync()
    {
        int passed = 0;
        void Check(bool condition, string description)
        {
            if (!condition) throw new InvalidOperationException("TCP loopback fixture failed: " + description);
            Console.WriteLine("PASS TCP LOOPBACK " + description);
            passed++;
        }
        using var watchdog = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        listener.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        listener.Listen(1);
        int port = ((IPEndPoint)listener.LocalEndPoint!).Port;
        var request = new TcpConnectRequest("synthetic-loopback-fixture", "127.0.0.1", "127.0.0.1", port);
        var probe = new TcpConnectProbe(inventory: _ => Task.FromResult(Inventory(address: "127.0.0.1", id: "synthetic-loopback-fixture")));
        Guid previousId = Guid.Empty;
        for (int run = 0; run < 2; run++)
        {
            var accept = listener.AcceptAsync(watchdog.Token).AsTask();
            var result = await probe.RunAsync(request, watchdog.Token).WaitAsync(watchdog.Token);
            using var accepted = await accept.WaitAsync(watchdog.Token);
            Check(result.Outcome == TcpConnectOutcome.Success && result.ConnectDuration.HasValue && result.AttemptElapsed.HasValue,
                "explicit disposable listener connect succeeds");
            Check(result.LocalEndpoint is { Address: "127.0.0.1", Port: > 0 } && result.RemoteEndpoint == new TcpEndpoint("127.0.0.1", port),
                "observed source/ephemeral port and exact assigned remote port");
            Check(result.OperationId != previousId && !probe.IsBusy && result.EgressQualification == "egress interface unverified",
                "fresh run identity and settled executor without routing claim");
            previousId = result.OperationId;
            var received = await accepted.ReceiveAsync(new byte[1], SocketFlags.None, watchdog.Token);
            Check(received == 0, "owned client closes without application payload");
        }
        Console.WriteLine($"{passed} opt-in TCP loopback checks passed. Synthetic source inventory; socket mechanics only, not Ethernet/OS qualification.");
        return passed;
    }

    private static TaskCompletionSource<T> NewCompletion<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private static Task<T> Watch<T>(Task<T> task) => task.WaitAsync(TimeSpan.FromSeconds(5));

    private sealed class Fixture
    {
        public ManualClock Clock { get; } = new();
        public FakeAttempt Attempt { get; } = new();
        public FakeTransport Transport { get; }
        public TcpConnectProbe Probe { get; }
        public int InventoryCalls { get; private set; }
        public Func<CancellationToken, Task<IReadOnlyList<EthernetInterfaceInfo>>> Inventory { get; set; }
            = _ => Task.FromResult(TcpConnectTests.Inventory());
        public Fixture()
        {
            Transport = new FakeTransport { Next = () => Attempt };
            Probe = new TcpConnectProbe(Transport, token => { InventoryCalls++; return Inventory(token); }, Clock);
        }
    }

    private sealed class FakeTransport : ITcpConnectTransport
    {
        public Func<IConnectAttempt> Next { get; set; } = () => new FakeAttempt();
        public Action? BeforeCreate { get; set; }
        public Exception? CreateError { get; set; }
        public int Created { get; private set; }
        public IPAddress? Source { get; private set; }
        public IPEndPoint? Destination { get; private set; }
        public IConnectAttempt CreateAttempt(IPAddress sourceAddress, IPEndPoint destination)
        {
            Created++; Source = sourceAddress; Destination = destination;
            BeforeCreate?.Invoke();
            if (CreateError is not null) throw CreateError;
            return Next();
        }
    }

    private sealed class FakeAttempt : IConnectAttempt
    {
        public Func<CancellationToken, Task<TcpConnectEvidence>> Connect { get; set; } = _ => Task.FromResult(Evidence);
        public Action? OnAbort { get; set; }
        public Task? Cleanup { get; set; }
        public Exception? DisposeError { get; set; }
        public TaskCompletionSource<bool> Disposing { get; } = NewCompletion<bool>();
        public int ConnectCalls { get; private set; }
        public int AbortCalls { get; private set; }
        public int DisposeCalls { get; private set; }
        public Task<TcpConnectEvidence> ConnectAsync(CancellationToken cancellationToken) { ConnectCalls++; return Connect(cancellationToken); }
        public void Abort() { AbortCalls++; OnAbort?.Invoke(); }
        public async ValueTask DisposeAsync()
        {
            DisposeCalls++; Disposing.TrySetResult(true);
            if (Cleanup is not null) await Cleanup;
            if (DisposeError is not null) throw DisposeError;
        }
    }

    // A minimal built-in TimeProvider subclass keeps all deadline assertions independent of wall-clock sleeps.
    private sealed class ManualClock : TimeProvider
    {
        private readonly object gate = new();
        private readonly List<ManualTimer> timers = [];
        private long timestamp;
        private DateTimeOffset utc = new(2026, 10, 28, 12, 0, 0, TimeSpan.Zero);
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() { lock (gate) return timestamp; }
        public override DateTimeOffset GetUtcNow() { lock (gate) return utc; }
        public void JumpUtc(TimeSpan value) { lock (gate) utc += value; }
        public void Advance(TimeSpan value)
        {
            List<ManualTimer> due;
            lock (gate)
            {
                timestamp += value.Ticks; utc += value;
                due = timers.Where(t => !t.Disposed && t.Due <= timestamp).ToList();
                foreach (var timer in due) timer.Due = timer.Period > 0 ? timestamp + timer.Period : long.MaxValue;
            }
            foreach (var timer in due) timer.Fire();
        }
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = new ManualTimer(this, callback, state);
            lock (gate) { timers.Add(timer); timer.Change(dueTime, period); }
            return timer;
        }
        private sealed class ManualTimer(ManualClock clock, TimerCallback callback, object? state) : ITimer
        {
            public long Due { get; set; }
            public long Period { get; set; }
            public bool Disposed { get; private set; }
            public bool Change(TimeSpan dueTime, TimeSpan period)
            {
                lock (clock.gate)
                {
                    if (Disposed) return false;
                    Due = dueTime == Timeout.InfiniteTimeSpan ? long.MaxValue : clock.timestamp + dueTime.Ticks;
                    Period = period == Timeout.InfiniteTimeSpan ? 0 : period.Ticks;
                    return true;
                }
            }
            public void Fire() { lock (clock.gate) { if (Disposed) return; } callback(state); }
            public void Dispose() { lock (clock.gate) Disposed = true; }
            public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
        }
    }
}
