using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Windows;
using ProtocolLatencyAnalyzer.Core;

namespace ProtocolLatencyAnalyzer.Desktop;

public sealed record InterfaceChoice(string Id, string DisplayName, string Details, string RecommendationReason = "")
{
    public IReadOnlyList<string> Addresses { get; init; } = [];
    public string OperationalStatus { get; init; } = "Unknown";
}
public sealed record ProtocolRow(string Name, string State, string Timing);
public sealed record EventRow(string Context, string Detail);

public sealed class DashboardViewModel : INotifyPropertyChanged
{
    private bool isDemo;
    private InterfaceChoice? selected;
    private string status = "Ready • no traffic sent or captured";
    private string title = "Dashboard";
    private string subtitle = "Network and protocol diagnostics";
    private readonly Queue<EventRow> diagnostics = new();
    private int maxVisibleEvents = 1000;
    private string interfaceGuidance = "Refresh to list local Ethernet adapters. Select the adapter for the network you want to inspect.";
    private Func<TcpConnectRequest, CancellationToken, Task<TcpConnectResult>>? tcpExecutor;
    private Func<bool>? tcpExecutorBusy;
    private CancellationTokenSource? tcpCancellation;
    private long tcpGeneration;
    private Guid tcpSessionId;
    private bool tcpClosed;
    private bool tcpRunning;
    private bool tcpInventoryPending;
    private bool tcpStorageBusy;
    private bool tcpUnavailable;
    private string tcpTargetAddress = "";
    private string tcpPortText = "";
    private string tcpTimeoutText = "3000";
    private string? tcpSourceAddress;
    private string tcpResultStatus = "No measurement started";
    private string tcpLatencyText = "Unavailable";
    private string tcpEndpointEvidence = "No endpoint evidence • egress interface unverified";

    public string InterfaceGuidance { get => interfaceGuidance; set { interfaceGuidance = value; Notify(); } }
    public long DroppedDiagnosticCount { get; private set; }
    public int MaxVisibleEvents { get => maxVisibleEvents; set { maxVisibleEvents = Math.Clamp(value, 10, 10_000); while (diagnostics.Count > maxVisibleEvents) { diagnostics.Dequeue(); DroppedDiagnosticCount++; } RefreshPreview(); Notify(nameof(DroppedDiagnosticCount)); Notify(nameof(Status)); } }
    public ObservableCollection<InterfaceChoice> Interfaces { get; } = [];
    public ObservableCollection<ProtocolRow> ProtocolRows { get; } = [];
    public ObservableCollection<EventRow> Events { get; } = [];
    public ObservableCollection<string> TcpSourceAddresses { get; } = [];
    public InterfaceChoice? SelectedInterface
    {
        get => selected;
        set
        {
            if (selected == value) return;
            var oldId = selected?.Id;
            var oldAddress = tcpSourceAddress;
            selected = value;
            InvalidateTcpContext();
            TcpSourceAddresses.Clear();
            if (value?.OperationalStatus == "Up")
                foreach (var address in value.Addresses.Where(IsCanonicalIpv4).Distinct(StringComparer.Ordinal)) TcpSourceAddresses.Add(address);
            tcpSourceAddress = oldId == value?.Id && oldAddress is not null && TcpSourceAddresses.Contains(oldAddress) ? oldAddress : null;
            Notify(); Notify(nameof(InterfaceDetails)); Notify(nameof(TcpSourceAddress)); NotifyTcpState(); InterfaceChanged?.Invoke();
        }
    }
    public string InterfaceDetails => SelectedInterface?.Details ?? "No Ethernet adapter selected. Refresh lists local adapters only.";
    public bool IsDemo
    {
        get => isDemo;
        set { if (isDemo == value) return; isDemo = value; InvalidateTcpContext(); RefreshPreview(); Notify(); Notify(nameof(DemoVisibility)); Notify(nameof(ChartCaption)); Notify(nameof(ChartEmpty)); NotifyTcpState(); PreviewChanged?.Invoke(); }
    }
    public Visibility DemoVisibility => IsDemo ? Visibility.Visible : Visibility.Collapsed;
    public string ChartCaption => IsDemo ? "Synthetic ICMP-style samples • illustrative ms • 24 fixed points" : "No timeline samples. TCP connect results appear under Active Tests.";
    public string ChartEmpty => IsDemo ? "" : "No session measurements";
    public string Status { get => DroppedDiagnosticCount == 0 ? status : $"{status} • {DroppedDiagnosticCount} older diagnostic entries discarded"; set { status = value; Notify(); } }
    public string PageTitle { get => title; set { title = value; Notify(); } }
    public string PageSubtitle { get => subtitle; set { subtitle = value; Notify(); } }
    public string TcpTargetAddress { get => tcpTargetAddress; set { if (tcpTargetAddress == value) return; tcpTargetAddress = value; InvalidateTcpContext(); Notify(); NotifyTcpState(); } }
    public string TcpPortText { get => tcpPortText; set { if (tcpPortText == value) return; tcpPortText = value; InvalidateTcpContext(); Notify(); NotifyTcpState(); } }
    public string TcpTimeoutText { get => tcpTimeoutText; set { if (tcpTimeoutText == value) return; tcpTimeoutText = value; InvalidateTcpContext(); Notify(); NotifyTcpState(); } }
    public string? TcpSourceAddress { get => tcpSourceAddress; set { if (tcpSourceAddress == value) return; tcpSourceAddress = value; InvalidateTcpContext(); Notify(); NotifyTcpState(); } }
    public bool TcpInventoryPending { get => tcpInventoryPending; set { if (tcpInventoryPending == value) return; tcpInventoryPending = value; if (value) InvalidateTcpContext(); Notify(); NotifyTcpState(); } }
    public bool TcpStorageBusy { get => tcpStorageBusy; set { tcpStorageBusy = value; NotifyTcpState(); } }
    public bool IsTcpRunning => tcpRunning;
    public bool TcpInputsEnabled => !tcpRunning && !tcpStorageBusy && !tcpClosed;
    public bool CanCancelTcp => tcpRunning && tcpCancellation is { IsCancellationRequested: false };
    public bool CanStartTcp => TcpInputsEnabled && !tcpInventoryPending && !isDemo && !tcpUnavailable && tcpExecutor is not null
        && !(tcpExecutorBusy?.Invoke() ?? false) && TryRequest(out _);
    public string TcpResultStatus { get => tcpResultStatus; private set { tcpResultStatus = value; Notify(); } }
    public string TcpLatencyText { get => tcpLatencyText; private set { tcpLatencyText = value; Notify(); } }
    public string TcpEndpointEvidence { get => tcpEndpointEvidence; private set { tcpEndpointEvidence = value; Notify(); } }
    public event Action? InterfaceChanged;
    public event Action? PreviewChanged;
    public event PropertyChangedEventHandler? PropertyChanged;
    public DashboardViewModel() => RefreshPreview();

    public void ConfigureTcpExecutor(Func<TcpConnectRequest, CancellationToken, Task<TcpConnectResult>> executor, Func<bool>? executorIsBusy = null)
    {
        if (tcpRunning || tcpExecutor is not null) throw new InvalidOperationException("TCP executor already configured.");
        tcpExecutor = executor; tcpExecutorBusy = executorIsBusy; NotifyTcpState(); RefreshPreview();
    }
    public void SetTcpSession(Guid id)
    {
        if (tcpSessionId == id) return;
        tcpSessionId = id; InvalidateTcpContext();
    }
    public void InvalidateTcpContext()
    {
        tcpGeneration++;
        if (tcpRunning) CancelTcp();
        TcpResultStatus = tcpRunning ? "Canceling • context changed; waiting for executor cleanup" : "No measurement started";
        TcpLatencyText = "Unavailable";
        TcpEndpointEvidence = "No endpoint evidence • egress interface unverified";
    }
    public void CloseTcp() { tcpClosed = true; InvalidateTcpContext(); NotifyTcpState(); }
    public void CancelTcp()
    {
        if (!tcpRunning || tcpCancellation is null || tcpCancellation.IsCancellationRequested) return;
        tcpCancellation.Cancel();
        TcpResultStatus = "Canceling • waiting for executor cleanup";
        TcpLatencyText = "Unavailable";
        NotifyTcpState();
    }
    public async Task StartTcpAsync()
    {
        if (!CanStartTcp || !TryRequest(out var request)) return;
        var generation = ++tcpGeneration;
        var sessionId = tcpSessionId;
        using var cancellation = new CancellationTokenSource();
        tcpCancellation = cancellation; tcpRunning = true;
        TcpResultStatus = "Running TCP connect"; TcpLatencyText = "Unavailable";
        TcpEndpointEvidence = "Waiting for endpoint evidence • egress interface unverified";
        NotifyTcpState();
        try
        {
            var result = await tcpExecutor!(request!, cancellation.Token);
            if (result.CleanupDiagnostic is not null) tcpUnavailable = true;
            if (tcpClosed || generation != tcpGeneration || sessionId != tcpSessionId) return;
            var outcome = cancellation.IsCancellationRequested ? TcpConnectOutcome.Cancelled : result.Outcome;
            TcpResultStatus = result.CleanupDiagnostic is null ? outcome.ToString() : $"{outcome} • cleanup failed; executor unavailable";
            TcpLatencyText = outcome == TcpConnectOutcome.Success && result.ConnectDuration is { } duration
                ? duration.TotalMilliseconds.ToString("0.###", CultureInfo.InvariantCulture) + " ms" : "Unavailable";
            static string Endpoint(TcpEndpoint? endpoint) => endpoint is null ? "Unavailable" : $"{endpoint.Address}:{endpoint.Port}";
            TcpEndpointEvidence = $"Observed source: {Endpoint(result.LocalEndpoint)}\nObserved destination: {Endpoint(result.RemoteEndpoint)}\n{result.EgressQualification}";
        }
        catch
        {
            if (!tcpClosed && generation == tcpGeneration && sessionId == tcpSessionId)
            { TcpResultStatus = "InternalError"; TcpLatencyText = "Unavailable"; TcpEndpointEvidence = "No endpoint evidence • egress interface unverified"; }
            // The injected/real executor did not prove a reusable terminal state.
            tcpUnavailable = true;
        }
        finally
        {
            tcpRunning = false; tcpCancellation = null;
            if (!tcpClosed)
            {
                if (generation != tcpGeneration) TcpResultStatus = "Cancelled • previous context discarded";
                RefreshPreview(); NotifyTcpState();
            }
        }
    }
    private bool TryRequest(out TcpConnectRequest? request)
    {
        request = null;
        if (selected is null || selected.OperationalStatus != "Up" || tcpSourceAddress is null || !TcpSourceAddresses.Contains(tcpSourceAddress)
            || !IsCanonicalIpv4(tcpTargetAddress) || !int.TryParse(tcpPortText, NumberStyles.None, CultureInfo.InvariantCulture, out var port) || port is < 1 or > 65535
            || !int.TryParse(tcpTimeoutText, NumberStyles.None, CultureInfo.InvariantCulture, out var timeout) || timeout is < 100 or > 10000) return false;
        request = new(selected.Id, tcpSourceAddress, tcpTargetAddress, port, timeout); return true;
    }
    private static bool IsCanonicalIpv4(string address)
    {
        if (!IPAddress.TryParse(address, out var parsed) || parsed.AddressFamily != AddressFamily.InterNetwork || parsed.ToString() != address) return false;
        return parsed.GetAddressBytes()[0] is > 0 and < 224;
    }
    private void NotifyTcpState()
    {
        Notify(nameof(IsTcpRunning)); Notify(nameof(TcpInputsEnabled)); Notify(nameof(CanStartTcp)); Notify(nameof(CanCancelTcp));
        PreviewChanged?.Invoke();
    }
    private void RefreshPreview()
    {
        ProtocolRows.Clear(); Events.Clear();
        foreach (var p in new[] { "ICMP", "TCP connect", "DNS", "HTTP / HTTPS" })
            ProtocolRows.Add(new(p, IsDemo ? "Synthetic preview" : p == "TCP connect" && tcpExecutor is not null ? tcpUnavailable ? "Unavailable • cleanup failed" : "Available • explicit start" : "Not implemented", IsDemo ? "12 ms (demo)" : "Unavailable"));
        if (IsDemo) Events.Add(new("DEMONSTRATION", "Fixed synthetic preview enabled; no measurements acquired."));
        foreach (var entry in diagnostics.TakeLast(Math.Max(0, MaxVisibleEvents - Events.Count))) Events.Add(entry);
    }
    public void RecordDiagnostic(string outcome)
    {
        diagnostics.Enqueue(new("Foundation operation", outcome));
        while (diagnostics.Count > MaxVisibleEvents) { diagnostics.Dequeue(); DroppedDiagnosticCount++; }
        RefreshPreview(); Notify(nameof(DroppedDiagnosticCount)); Notify(nameof(Status));
    }
    private void Notify([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new(name));
}
