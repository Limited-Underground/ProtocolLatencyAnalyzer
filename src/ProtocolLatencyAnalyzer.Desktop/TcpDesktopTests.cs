using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ProtocolLatencyAnalyzer.Core;

namespace ProtocolLatencyAnalyzer.Desktop;

/// <summary>Explicit offline validation: real WPF controls, synthetic executor and inventory, no sockets.</summary>
internal static class TcpDesktopTests
{
    private static int passed;
    private static readonly Guid SessionId = Guid.Parse("9ccda63e-805f-47a0-9ec9-10839939a99e");
    private static readonly EthernetInterfaceInfo Adapter = new("fixture-ethernet", "Synthetic Ethernet fixture", "Up", 1_000_000_000,
        ["192.0.2.10", "192.0.2.11", "2001:db8::10"]);

    public static async Task<int> RunAsync()
    {
        passed = 0;
        Require(Thread.CurrentThread.GetApartmentState() == ApartmentState.STA && Application.Current.Dispatcher.CheckAccess(),
            "validation runs on the actual STA WPF dispatcher");
        await VerifyViewModelAsync();
        await VerifyControlsAsync();
        Console.Error.WriteLine($"{passed} TCP desktop checks passed. Synthetic inventory/executor; no socket or network I/O.");
        return passed;
    }

    private static void Require(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("TCP desktop validation failed: " + name);
        passed++;
        Console.Error.WriteLine("PASS TCP DESKTOP " + name);
    }

    private static DashboardViewModel Model(FakeExecutor executor)
    {
        var model = new DashboardViewModel();
        model.ConfigureTcpExecutor(executor.RunAsync, () => executor.IsBusy);
        model.SetTcpSession(SessionId);
        var choice = new InterfaceChoice(Adapter.Id, Adapter.Name, "Synthetic source metadata")
        { Addresses = Adapter.Addresses, OperationalStatus = Adapter.OperationalStatus };
        model.Interfaces.Add(choice);
        model.SelectedInterface = choice;
        return model;
    }

    private static void Fill(DashboardViewModel model)
    {
        model.TcpSourceAddress = "192.0.2.10";
        model.TcpTargetAddress = "192.0.2.20";
        model.TcpPortText = "443";
        model.TcpTimeoutText = "3000";
    }

    private static async Task VerifyViewModelAsync()
    {
        var executor = new FakeExecutor();
        var model = Model(executor);
        Require(executor.Requests.Count == 0 && !model.IsTcpRunning, "construction and adapter selection cannot start a measurement");
        Require(model.TcpTimeoutText == "3000" && string.IsNullOrEmpty(model.TcpTargetAddress) && string.IsNullOrEmpty(model.TcpPortText),
            "target and port are blank and timeout defaults to 3000ms");
        Require(model.TcpSourceAddress is null && model.TcpSourceAddresses.SequenceEqual(new[] { "192.0.2.10", "192.0.2.11" }),
            "structured source metadata offers only IPv4 addresses without automatic selection");
        Require(!model.CanStartTcp && !model.CanCancelTcp && model.TcpLatencyText == "Unavailable", "empty initial TCP state is unavailable and cannot start");
        Fill(model);
        Require(model.CanStartTcp, "complete explicit request enables Start");
        foreach (var target in new[] { "", "localhost", "https://192.0.2.20", "192.0.2.0/24", "127.1", "0192.0.2.20", "::1", "0.0.0.0", "224.0.0.1", "255.255.255.255" })
        {
            model.TcpTargetAddress = target;
            await model.StartTcpAsync();
            Require(!model.CanStartTcp && executor.Requests.Count == 0, "invalid target is rejected before executor invocation: " + target);
        }
        Fill(model);
        foreach (var port in new[] { "", "0", "65536", "1.5", "port" })
        {
            model.TcpPortText = port;
            await model.StartTcpAsync();
            Require(!model.CanStartTcp && executor.Requests.Count == 0, "invalid port cannot invoke executor");
        }
        Fill(model);
        foreach (var timeout in new[] { "99", "10001", "3.5", "timeout" })
        {
            model.TcpTimeoutText = timeout;
            await model.StartTcpAsync();
            Require(!model.CanStartTcp && executor.Requests.Count == 0, "invalid timeout cannot invoke executor");
        }
        Fill(model);
        model.TcpSourceAddress = "192.0.2.99";
        await model.StartTcpAsync();
        Require(!model.CanStartTcp && executor.Requests.Count == 0, "unlisted source address cannot be substituted or sent");
        Fill(model);
        model.IsDemo = true;
        await model.StartTcpAsync();
        Require(!model.CanStartTcp && executor.Requests.Count == 0 && model.IsDemo, "synthetic preview cannot start real execution or silently change mode");
        model.IsDemo = false;
        model.TcpInventoryPending = true;
        await model.StartTcpAsync();
        Require(!model.CanStartTcp && executor.Requests.Count == 0, "pending inventory prevents a start");
        model.TcpInventoryPending = false;
        model.TcpStorageBusy = true;
        await model.StartTcpAsync();
        Require(!model.CanStartTcp && executor.Requests.Count == 0, "storage operation prevents conflicting measurement");
        model.TcpStorageBusy = false;

        foreach (var (port, timeout) in new[] { ("1", "100"), ("65535", "10000") })
        {
            Fill(model);
            model.TcpPortText = port;
            model.TcpTimeoutText = timeout;
            await model.StartTcpAsync();
            Require(executor.Requests[^1].DestinationPort == int.Parse(port, CultureInfo.InvariantCulture)
                && executor.Requests[^1].TimeoutMilliseconds == int.Parse(timeout, CultureInfo.InvariantCulture), "port and timeout bounds are passed unchanged");
        }
        Require(model.TcpResultStatus.Contains("Success", StringComparison.OrdinalIgnoreCase)
            && model.TcpLatencyText.Contains("12", StringComparison.Ordinal) && model.TcpLatencyText.Contains("ms", StringComparison.Ordinal),
            "successful connect shows its measured duration");
        Require(model.TcpEndpointEvidence.Contains("192.0.2.10", StringComparison.Ordinal)
            && model.TcpEndpointEvidence.Contains("192.0.2.20", StringComparison.Ordinal)
            && model.TcpEndpointEvidence.Contains("unverified", StringComparison.OrdinalIgnoreCase), "observed endpoints retain egress qualification");

        foreach (var outcome in new[] { TcpConnectOutcome.ConnectionRefused, TcpConnectOutcome.TimedOut, TcpConnectOutcome.Cancelled,
            TcpConnectOutcome.SourceUnavailable, TcpConnectOutcome.SourceInventoryUnavailable, TcpConnectOutcome.AccessDenied,
            TcpConnectOutcome.NetworkUnreachable, TcpConnectOutcome.HostUnreachable, TcpConnectOutcome.SocketError, TcpConnectOutcome.InternalError })
        {
            Fill(model);
            executor.Complete = request => Result(request, outcome);
            await model.StartTcpAsync();
            Require(model.TcpLatencyText == "Unavailable" && model.TcpResultStatus.Contains(outcome.ToString(), StringComparison.OrdinalIgnoreCase),
                "failure classification has unavailable latency: " + outcome);
        }

        var pending = new FakeExecutor();
        var completion = NewCompletion<TcpConnectResult>();
        pending.Pending = completion.Task;
        var running = Model(pending);
        Fill(running);
        var operation = running.StartTcpAsync();
        Require(running.IsTcpRunning && !running.CanStartTcp && running.CanCancelTcp && !running.TcpInputsEnabled, "running state disables inputs and leaves Cancel available");
        await running.StartTcpAsync();
        Require(pending.Requests.Count == 1, "second Start cannot overlap the first operation");
        running.CancelTcp();
        Require(pending.LastToken.IsCancellationRequested && running.IsTcpRunning, "Cancel signals the executor but does not fake cleanup completion");
        completion.SetResult(Result(pending.Requests[0], TcpConnectOutcome.Cancelled));
        await operation;
        Require(!running.IsTcpRunning && running.TcpLatencyText == "Unavailable", "settled cancellation permits a fresh operation without a zero measurement");

        var ignoredCancel = new FakeExecutor();
        var ignoredCompletion = NewCompletion<TcpConnectResult>();
        ignoredCancel.Pending = ignoredCompletion.Task;
        var canceledModel = Model(ignoredCancel);
        Fill(canceledModel);
        var canceledOperation = canceledModel.StartTcpAsync();
        canceledModel.CancelTcp();
        Require(canceledModel.IsTcpRunning, "canceled UI retains running ownership while executor cleanup is pending");
        ignoredCompletion.SetResult(Result(ignoredCancel.Requests[0], TcpConnectOutcome.Success));
        await canceledOperation;
        Require(canceledModel.TcpLatencyText == "Unavailable" && !canceledModel.TcpResultStatus.Contains("Success", StringComparison.OrdinalIgnoreCase),
            "late success after a user cancellation cannot become a displayed measurement");

        foreach (var invalidate in new Action<DashboardViewModel>[] {
            m => m.InvalidateTcpContext(), m => m.SetTcpSession(Guid.NewGuid()), m => m.CloseTcp(),
            m => m.SelectedInterface = new InterfaceChoice("another", "Other synthetic adapter", "fixture") { Addresses = ["192.0.2.30"], OperationalStatus = "Up" } })
        {
            var lateExecutor = new FakeExecutor();
            var lateCompletion = NewCompletion<TcpConnectResult>();
            lateExecutor.Pending = lateCompletion.Task;
            var late = Model(lateExecutor);
            Fill(late);
            var task = late.StartTcpAsync();
            invalidate(late);
            lateCompletion.SetResult(Result(lateExecutor.Requests[0], TcpConnectOutcome.Success));
            await task;
            Require(late.TcpLatencyText == "Unavailable" && !late.TcpResultStatus.Contains("Success", StringComparison.OrdinalIgnoreCase),
                "invalidated source/session/closed context rejects late successful completion");
        }

        var refresh = Model(new FakeExecutor());
        Fill(refresh);
        refresh.SelectedInterface = new InterfaceChoice(Adapter.Id, "Refreshed synthetic adapter", "fixture")
        { Addresses = ["192.0.2.11"], OperationalStatus = "Up" };
        Require(refresh.TcpSourceAddress is null && refresh.TcpSourceAddresses.SequenceEqual(new[] { "192.0.2.11" }) && !refresh.CanStartTcp,
            "removed source address clears explicit selection without fallback");

        var cleanup = new FakeExecutor { KeepBusy = true, Complete = request => Result(request, TcpConnectOutcome.Success)
            with { CleanupDiagnostic = "CleanupFailedExecutorUnavailable" } };
        var unavailable = Model(cleanup);
        Fill(unavailable);
        await unavailable.StartTcpAsync();
        Require(!unavailable.CanStartTcp, "unproved executor cleanup cannot be replaced or reused");
        var calls = cleanup.Requests.Count;
        await unavailable.StartTcpAsync();
        Require(cleanup.Requests.Count == calls, "cleanup failure prevents another execution request");
    }

    private static async Task VerifyControlsAsync()
    {
        var executor = new FakeExecutor();
        var window = new MainWindow(false, executor.RunAsync, () => executor.IsBusy, suppressInventory: true);
        bool closed = false;
        window.Closed += (_, _) => closed = true;
        window.ApplyInventoryForValidation([Adapter]);
        var navigation = Control<ListBox>(window, "Navigation");
        navigation.SelectedIndex = 1;
        await PumpAsync();
        Require(Control<FrameworkElement>(window, "TcpPanel").Visibility == Visibility.Visible, "existing Active Tests navigation displays the actual TCP panel");
        var adapter = Control<ComboBox>(window, "TcpAdapterCombo");
        adapter.SelectedItem = window.Model.Interfaces.Single();
        adapter.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
        await PumpAsync();
        var source = Control<ComboBox>(window, "TcpSourceCombo");
        Require(source.Items.Count == 2 && source.SelectedItem is null, "actual source combo exposes IPv4 choices with no automatic selection");
        source.SelectedItem = "192.0.2.10";
        source.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
        SetText(window, "TcpTargetInput", "192.0.2.20");
        SetText(window, "TcpPortInput", "443");
        SetText(window, "TcpTimeoutInput", "3000");
        window.SetSessionForValidation(new SessionDocument { Id = SessionId, Name = "Synthetic UI session", SelectedInterfaceId = Adapter.Id });
        await PumpAsync();
        // A session restore may correctly clear a transient source selection. Re-select explicitly.
        source.SelectedItem = "192.0.2.10";
        source.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
        await PumpAsync();
        Require(window.Model.TcpTargetAddress == "192.0.2.20" && window.Model.TcpPortText == "443" && window.Model.TcpTimeoutText == "3000"
            && window.Model.TcpSourceAddress == "192.0.2.10", "actual controls update the bound explicit request fields");
        var start = Control<Button>(window, "TcpStartButton");
        var cancel = Control<Button>(window, "TcpCancelButton");
        Require(start.IsEnabled && !cancel.IsEnabled && executor.Requests.Count == 0, "actual buttons remain idle until explicit Start");
        var sessionBefore = window.SessionSnapshot;
        var configBefore = window.ConfigurationSnapshot;
        var exportBefore = window.MetadataExportSnapshot;
        var dirtyBefore = window.SessionDirty;
        start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await UntilAsync(() => executor.Requests.Count == 1 && !window.Model.IsTcpRunning);
        Require(Control<TextBlock>(window, "TcpLatencyTextBlock").Text.Contains("12", StringComparison.Ordinal)
            && Control<TextBlock>(window, "TcpResultText").Text.Contains("Success", StringComparison.OrdinalIgnoreCase), "actual result text bindings display a successful measured connect");
        Require(window.SessionSnapshot == sessionBefore && window.ConfigurationSnapshot == configBefore && window.MetadataExportSnapshot == exportBefore
            && window.SessionDirty == dirtyBefore, "measurement leaves actual session/configuration/export snapshots and dirty state unchanged");

        executor.Complete = request => Result(request, TcpConnectOutcome.ConnectionRefused);
        start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await UntilAsync(() => executor.Requests.Count == 2 && !window.Model.IsTcpRunning);
        Require(Control<TextBlock>(window, "TcpLatencyTextBlock").Text == "Unavailable"
            && Control<TextBlock>(window, "TcpResultText").Text.Contains("ConnectionRefused", StringComparison.OrdinalIgnoreCase), "actual failure bindings never render zero milliseconds");

        foreach (var size in new[] { new Size(1280, 800), new Size(1536, 1024) })
        {
            var visual = (FrameworkElement)window.Content;
            visual.Measure(size);
            visual.Arrange(new Rect(new Point(), size));
            visual.UpdateLayout();
            Require(visual.IsMeasureValid && visual.IsArrangeValid && double.IsFinite(visual.DesiredSize.Width)
                && start.ActualWidth > 0 && cancel.ActualWidth > 0 && Control<TextBox>(window, "TcpTargetInput").ActualWidth > 0,
                "actual Active Tests controls measure and arrange at " + size);
            foreach (var element in new FrameworkElement[] { start, cancel, source, adapter, Control<TextBox>(window, "TcpTargetInput"),
                Control<TextBox>(window, "TcpPortInput"), Control<TextBox>(window, "TcpTimeoutInput") })
            {
                var left = element.TranslatePoint(new Point(), visual).X;
                Require(left >= -1 && left + element.ActualWidth <= size.Width + 1, "TCP control stays within horizontal viewport at " + size);
            }
        }
        SaveSyntheticScreenshot(window);
        var completion = NewCompletion<TcpConnectResult>();
        executor.Pending = completion.Task;
        start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await UntilAsync(() => window.Model.IsTcpRunning);
        Require(!start.IsEnabled && cancel.IsEnabled && !source.IsEnabled && !adapter.IsEnabled
            && !Control<TextBox>(window, "TcpTargetInput").IsEnabled, "running WPF controls preserve Cancel while disabling conflicting inputs");
        Require(!window.CanUseFileCommands && !ApplicationCommands.New.CanExecute(null, window), "running TCP blocks conflicting file/session commands");
        var callsBeforeRefresh = executor.Requests.Count;
        window.ApplyInventoryForValidation([Adapter with { Addresses = ["192.0.2.11"] }]);
        Require(executor.Requests.Count == callsBeforeRefresh, "inventory application cannot implicitly launch another measurement");
        cancel.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Require(executor.LastToken.IsCancellationRequested && window.Model.IsTcpRunning, "actual Cancel button signals pending operation and waits for cleanup");
        window.Close();
        Require(!closed && executor.LastToken.IsCancellationRequested, "window close cancels and defers closure while operation is outstanding");
        completion.SetResult(Result(executor.Requests[^1], TcpConnectOutcome.Success));
        await UntilAsync(() => !window.Model.IsTcpRunning);
        Require(window.Model.TcpLatencyText == "Unavailable" && window.SessionSnapshot == sessionBefore
            && window.MetadataExportSnapshot == exportBefore, "late completion after source/close invalidation cannot update or persist measurement");
        window.SetSessionForValidation(new SessionDocument { Id = SessionId, Name = "Synthetic UI session", SelectedInterfaceId = Adapter.Id });
        window.Close();
        Require(closed, "window can close after actual cleanup settles");
    }

    private static T Control<T>(MainWindow window, string name) where T : FrameworkElement
        => window.FindName(name) as T ?? throw new InvalidOperationException("Missing WPF validation control: " + name);
    private static void SetText(MainWindow window, string name, string value)
    {
        var field = Control<TextBox>(window, name);
        field.Text = value;
        field.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
    }
    private static async Task PumpAsync() => await Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
    private static async Task UntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(5);
        while (!condition())
        {
            if (DateTime.UtcNow >= deadline) throw new TimeoutException("Synthetic WPF validation did not settle.");
            await Task.Delay(1);
            await PumpAsync();
        }
        await PumpAsync();
    }
    private static TaskCompletionSource<T> NewCompletion<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    private static TcpConnectResult Result(TcpConnectRequest request, TcpConnectOutcome outcome)
        => new(Guid.NewGuid(), request, outcome, DateTimeOffset.Parse("2026-10-28T12:00:00Z", CultureInfo.InvariantCulture),
            DateTimeOffset.Parse("2026-10-28T12:00:00.012Z", CultureInfo.InvariantCulture), outcome == TcpConnectOutcome.Success ? TimeSpan.FromMilliseconds(12) : null,
            TimeSpan.FromMilliseconds(12), outcome == TcpConnectOutcome.Success ? new(request.SourceAddress!, 49152) : null,
            outcome == TcpConnectOutcome.Success ? new(request.DestinationAddress!, request.DestinationPort!.Value) : null,
            outcome == TcpConnectOutcome.TimedOut ? TcpTimeoutOrigin.Application : TcpTimeoutOrigin.None, null, outcome.ToString());

    private static void SaveSyntheticScreenshot(MainWindow window)
    {
        var root = Path.GetFullPath(Path.Combine(".artifacts", "validation", "tcp-desktop-ui-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);
        var visual = (FrameworkElement)window.Content;
        var image = new RenderTargetBitmap(1536, 1024, 96, 96, PixelFormats.Pbgra32);
        image.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        var output = Path.Combine(root, "tcp-active-tests-synthetic.png");
        using (var stream = File.Create(output)) encoder.Save(stream);
        Console.Error.WriteLine("TCP desktop synthetic screenshot: " + output);
    }

    private sealed class FakeExecutor
    {
        public List<TcpConnectRequest> Requests { get; } = [];
        public CancellationToken LastToken { get; private set; }
        public bool IsBusy { get; private set; }
        public bool KeepBusy { get; init; }
        public Task<TcpConnectResult>? Pending { get; set; }
        public Func<TcpConnectRequest, TcpConnectResult> Complete { get; set; } = request => Result(request, TcpConnectOutcome.Success);
        public async Task<TcpConnectResult> RunAsync(TcpConnectRequest request, CancellationToken token)
        {
            Requests.Add(request);
            LastToken = token;
            IsBusy = true;
            try { return Pending is { } pending ? await pending : Complete(request); }
            finally { IsBusy = KeepBusy; }
        }
    }
}
