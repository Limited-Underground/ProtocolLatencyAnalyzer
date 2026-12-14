# Protocol Latency Analyzer

Windows-first portable network diagnostics by Limited Underground.

## Current state — December 1, 2026

- **One source.** `main` now holds everything: the desktop foundation, the TCP
  connect preview from [issue #5](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer/issues/5) and its packaging fixes. Until now
  the TCP preview existed only as uncommitted changes on my PC, and two
  documentation commits had never been published. I merged all three; their
  history is kept in the merge commits.
- **What works.** WPF dashboard, read-only Ethernet inventory, explicit JSON
  configuration and SQLite sessions, and one explicitly started TCP connect over
  numeric IPv4 with Start/Cancel and honest success/failure results.
- **Checks.** `scripts/Test.ps1` checks offline storage, metadata export and TCP behavior.
  The built app's `--verify-tcp-ui` mode runs 86 WPF control checks. None of them
  send network traffic.
- **Status.** New features are parked while I finish another project. Work that
  needs no hardware (documentation, tests, fixes) continues. Open gates:
  [#3](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer/issues/3) portable package and host checks, [#4](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer/issues/4) target-OS
  acceptance, and my review of the TCP slice in #5.
- **Long paths.** Session paths of 260 characters or more work only when Windows
  long paths are enabled (off by default); the app now declares long-path support.
  Otherwise it says the path is too long instead of showing SQLite error 14.

Read next: [the handoff](CONTRIBUTING.md#current-handoff),
[architecture and measurement limits](docs/ARCHITECTURE.md) and
[build and recovery](docs/BUILD_AND_RECOVERY.md). [Project #2](https://github.com/orgs/Limited-Underground/projects/2) tracks tasks.
AI contributors start with [AGENTS](AGENTS.md).

Documentation checks need only Python's standard library:

```text
python scripts/Check-Documentation.py --self-test
```

## Retained historical record

The following is the original Phase 1 foundation usage/evidence. Its “current host”,
Phase 2, branding, Project visibility and permission statements are dated context,
not a description of the later private TCP preview, live tracking or new authority.
The current routes above take precedence. No historical command is an instruction
to execute during this documentation task.

**By Limited Underground**

Windows-first portable network diagnostics application, with a reusable core intended for a future Linux application. Phase 1 provides the desktop foundation: dashboard shell, read-only Ethernet inventory, capability reporting, configuration, local sessions, and logging. Protocol transmissions and packet capture are not implemented in this phase.

The dashboard follows the approved information-dense reference. Any demonstration data is synthetic and must be identified as such. Missing live measurements appear unavailable; a backend's presence is not proof of capture capability. Visual styling is provisional pending official brand assets and a theme decision.

## Build and run

Requires Windows, PowerShell 7, and the .NET 10 SDK for development and package verification. From the project directory:

```powershell
.\scripts\Build.ps1
.\scripts\Test.ps1
dotnet run --project .\src\ProtocolLatencyAnalyzer.Desktop
.\scripts\Publish.ps1
.\scripts\Verify-Package.ps1
```

The test project is a console-based foundation test runner. Publish artifacts are written beneath `.artifacts`. Publishing and verification preserve existing outputs; use matching `-OutputName win-x64-review2` arguments for a fresh candidate. The verification script checks the ZIP checksum, extracts it into a new project-local directory, then runs synthetic layout, storage, and render checks, followed by a real-window startup/dispatcher check that initiates read-only local adapter inventory. No network acquisition occurs. Verification has a 60-second timeout per process.

The intended distribution is a self-contained Windows x64 portable package using .NET/WPF 10.0.13; it should not require a separately installed .NET runtime. Normal-build and Windows-runtime package locks are separate. Actual package and operating-system validation is recorded in [Phase 1 acceptance](docs/PHASE1_ACCEPTANCE.md). An SDK build or offscreen render does not establish interactive workflow or all-OS acceptance.

On the current host, a concurrent copy to the USB application drive caused startup checks to exceed 60 seconds. The same USB smoke check passed during an owner-approved brief pause and timed out again after the copy resumed. Once no copy process was running, a fresh extraction of the unchanged package passed all four USB checks, including real-window startup in 2.334 seconds. The local-folder checks, USB data storage and native workflows also passed. See [the startup investigation](docs/PHASE1_WINDOWS_HOST_CHECKS.md). No timeout increase, security exclusion or application workaround was adopted. Clean-machine, other-OS and owner acceptance remain pending; Phase 2 has not started.

## Choosing an Ethernet adapter

The adapter list shows connection state and places suggested choices first. Suggestions use local link status, a usable IP address and a configured gateway. Virtual-adapter labels are name/description hints, not hardware verification. Multiple matching adapters remain visible as ambiguous choices. A suggestion does not prove Internet access, active traffic, or the route to a particular destination; select the network you intend to inspect.

Session commands are under **File**: New (Ctrl+N), Open (Ctrl+O), Save (Ctrl+S), Export metadata (Ctrl+E), and Exit. Configuration is under **Tools > Settings**. Selecting an adapter or changing a session does not start testing or capture.

## Data and privacy

Choose a writable data location explicitly when saving a session. Configuration files are explicitly saved/loaded; no configuration is silently loaded on startup. Diagnostics are fixed-message, bounded, memory-only operation records. Session metadata may contain interface identifiers; protect saved files and deliberate exports appropriately. Storage failures produce a clear error rather than a silent relocation. No capture, protocol traffic, automatic telemetry, or cloud upload is part of Phase 1. Do not save credentials or private captures into this source tree.

## Structure and status

- `src/ProtocolLatencyAnalyzer.Core`: platform-neutral contracts and models.
- `src/ProtocolLatencyAnalyzer.Infrastructure`: JSON configuration, SQLite sessions, and read-only Ethernet inventory.
- `src/ProtocolLatencyAnalyzer.Desktop`: WPF dashboard, interaction, and platform presentation.
- `tests/ProtocolLatencyAnalyzer.Tests`: foundation verification.
- `docs`: assessment, decisions, roadmap, and acceptance evidence.

Windows 11 and Server 2019/2022/2025 are target platforms, not a completed validation claim. Linux is future work; WPF itself is Windows-only. macOS has no current commitment. Phase 1 source and documentation are published in the [public repository](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer), with progress in the [public Project](https://github.com/orgs/Limited-Underground/projects/2). Source publication does not constitute a release or website publication. See [GitHub setup](docs/GITHUB_SETUP.md).

Application license: **Apache-2.0**, selected by the owner. Third-party components retain their own licenses; review the resolved dependency graph and notices before distribution.

Start with [architecture](docs/ARCHITECTURE_PROPOSAL.md), [decisions](docs/DECISION_LOG.md), and [roadmap](docs/ROADMAP.md). Historical intake files are retained locally and excluded from publication. The decision log records the current owner-approved direction.

## Phase 1 preview

![Phase 1 dashboard showing explicitly synthetic data](docs/images/dashboard-phase1.png)

The preview was rendered by the packaged WPF application. No protocol traffic or capture produced these readings. See the [sanitized host evidence](docs/validation/PHASE1_HOST_RESULTS.json) and [acceptance checklist](docs/PHASE1_ACCEPTANCE.md) for passed checks and outstanding testing. Local ZIPs and caches are not included in the source repository; reproduce them with the scripts above.


## Current Windows host validation

The local-folder and USB portable package each passed four executable checks on the current host, including real-window rendering, dispatcher responsiveness and clean closure. The USB checks passed after the concurrent copy process ended. The 41 foundation/storage checks also pass with an explicit USB data root; see [current host evidence](docs/PHASE1_WINDOWS_HOST_CHECKS.md).

To verify a package from a deliberately selected new local execution folder while retaining project-local evidence:

```powershell
$reviewFolder = Join-Path $env:TEMP ("PLA-review-" + [guid]::NewGuid().ToString("N"))
.\scripts\Verify-Package.ps1 -OutputName win-x64-review -ExecutionDirectory $reviewFolder
```

Use the same OutputName passed to Publish. Existing execution and validation destinations are preserved. Running a portable folder locally and using USB for session data are distinct from direct USB executable qualification.

## Headless TCP-connect slice — issue #5

The owner-approved IPv4 TCP executor is available through `TcpConnectProbe.RunAsync` in Infrastructure, using the immutable Core TCP request/result contracts. The initial checkpoint below describes the headless API and tests. The later desktop-integration checkpoint adds Active Tests start/cancel/results controls; durable measurement storage/export remains unimplemented. Dashboard demonstration values remain synthetic.

A request requires an explicit stable Ethernet adapter ID, source IPv4 address, numeric IPv4 destination and port. There is no default target or port. One explicit request makes one connection attempt with no application retries; default connect timeout is 3000 ms (100..10000 ms allowed). Source inventory and binding must match; there is no address/adapter fallback. No DNS lookup, TLS handshake or application payload is sent. Socket-connect duration uses monotonic timing and does not establish packet RTT, physical egress or application health. See [the approved scope and actual validation](docs/PROTOCOL_CAPABILITIES.md#implementation-checkpoint--october-28-2026).

The connect deadline excludes inventory/binding/cleanup. Cancellation suppresses late starts, aborts the owned socket and retains the busy guard until real cleanup settles. Native inventory may be uncancellable. A cleanup failure returns a fixed `CleanupDiagnostic` and keeps that executor unavailable; do not interpret a selected terminal result as successful cleanup.

Run the normal locked build plus all offline foundation/TCP checks:

```powershell
.\scripts\Test.ps1
```

The default runner uses synthetic inventory/transport/time fixtures and performs no socket/network I/O. To explicitly run the approved disposable local listener fixture as well:

```powershell
dotnet run --project .\tests\ProtocolLatencyAnalyzer.Tests --configuration Release --no-build -- --tcp-loopback
```

The listener binds only `127.0.0.1:0`; its assigned port is passed directly to the probe with synthetic source inventory. There is no port search or external-network probe. Existing positional fixture roots and `--storage-root <absolute-existing-.artifacts-directory>` remain supported, including with `--tcp-loopback`. Loopback proves socket mechanics, not Ethernet routing or target-OS qualification. A non-loopback runtime trial requires its own concrete authorization.

The validated Release build had zero warnings/errors. The unchanged 41 foundation checks, 186 deterministic TCP checks and 8 opt-in loopback checks passed on the current host. No package/USB/GUI/Server qualification was repeated, no dependency/lockfile changed and no release/publication occurred. The implementation remains uncommitted in the retained isolated task worktree identified by the existing acceptance handoff. See the subsequent desktop checkpoint for current UI validation.

## TCP desktop integration — October 28, 2026

The existing **Active Tests** page now runs the validated one-attempt TCP IPv4 executor. Startup, navigation, inventory, session/configuration load and adapter selection never start a measurement.

1. Choose the Ethernet adapter and explicitly select one listed source IPv4 address. No address is selected automatically, even if only one is available. Use Dashboard Refresh if adapter metadata needs updating.
2. Enter one numeric target IPv4 address and target port (1..65535). Both begin blank. The default connect timeout is 3000 ms; supported bounds are 100..10000 ms.
3. Select **Start TCP connect**. Target/source inputs, Refresh and conflicting session/configuration/file actions are guarded until the operation settles. Navigation and **Cancel** remain available. Demonstration mode disables Start.
4. Read the outcome and socket-connect duration. Only success displays a measured duration; failures show **Unavailable** plus their classification. Observed endpoints retain the qualification that physical egress is unverified.

Cancel requests executor cancellation and waits for actual cleanup; it does not claim immediate OS-query cancellation. Late success after cancel, source/session change or close intent cannot overwrite the current result. Closing during a run requests cancellation and leaves the window open; close again after cleanup to use the existing unsaved-session confirmation. A cleanup failure disables further starts with that executor.

Results, target, timeout and source-address choices are transient. Measurements are not added to sessions, configuration, events, exports or the dirty indicator. The existing adapter-ID session context is preserved. There is no DNS lookup, application payload, TLS exchange, additional protocol, external scan or measurement report.

Offline desktop verification after `scripts/Test.ps1`:

```powershell
$check = Start-Process -FilePath .\src\ProtocolLatencyAnalyzer.Desktop\bin\Release\net10.0-windows\ProtocolLatencyAnalyzer.exe -ArgumentList '--verify-tcp-ui' -Wait -PassThru
$check.ExitCode
```

The explicit mode exercises real WPF controls and the STA dispatcher with synthetic inventory/execution and no sockets. It retains a synthetic screenshot beneath a unique `.artifacts/validation/tcp-desktop-ui-*` directory. Zero exit status is required; validation has a 60-second watchdog. The existing `--smoke-check` mode remains available for foundation/demo/layout regression.

Current validation: Release solution build **0 warnings/errors**; **41 foundation + 186 TCP + 86 desktop checks passed**; affected WPF smoke/layout mode passed. Layout was checked at 1280x800 and 1536x1024 and the synthetic Active Tests render was visually inspected. These results qualify the named development-build cases, not a portable release, physical Ethernet routing, external targets or the Server OS matrix. See [the maintained acceptance handoff](docs/PHASE1_ACCEPTANCE.md).
## Running a portable TCP preview

Extract the ZIP into a new writable folder, keep its files together, and run "ProtocolLatencyAnalyzer.exe". Do not launch directly inside the ZIP. The candidate includes its pinned .NET/WPF runtime; a separate SDK is for source development, not normal preview execution.

Open Active Tests and explicitly select an Ethernet adapter and source IPv4 address, enter an authorized numeric target IPv4 and port, then select Start. The default connect timeout is 3000 ms. Cancel waits for cleanup; close again after cleanup if closing requested cancellation. Results remain in memory and are not saved/exported. No target is probed automatically. This is a current-host preview candidate, not a claim that every Windows target has passed qualification.

## October 29 preview package limits and verification

The tested local TCP candidate is `ProtocolLatencyAnalyzer-0.1.0-win-x64-tcp-preview-20261029-r2.zip`, SHA-256 `66bb169b749de0ee3f70339a0798c7edea4f49c2d9035b86a01c06d7ceea6c13`. Its immutable contents predate this closeout note. It is not a published or fully qualified release.

Known limitation: the default deeply nested verifier storage path produced an expected 266-character session filename and failed. The identical extracted package passed with an explicitly shorter fixture root. Use a short, deliberately chosen writable data location for this preview; long-path acceptance remains open. No native root-cause claim or silent relocation is made.

`Verify-Package.ps1` now accepts optional `-ValidationName` for a fresh receipt directory while reusing an unchanged ZIP, and `-StorageDirectory` for an explicit new absolute synthetic fixture root containing a `.artifacts` directory segment. Existing destinations are rejected before extraction. Defaults and 60-second process deadlines are unchanged. Keep original failure receipts. A passing short-path run does not qualify long paths or Windows Server.