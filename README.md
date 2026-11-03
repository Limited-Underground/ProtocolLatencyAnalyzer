# Protocol Latency Analyzer

Windows-first portable diagnostics by Limited Underground. **Product development
is frozen indefinitely; authorized documentation maintenance continues.** Start
with [the current handoff](CONTRIBUTING.md#current-handoff),
[architecture and measurement boundaries](docs/ARCHITECTURE.md), and
[build and recovery](docs/BUILD_AND_RECOVERY.md).

| Source profile | Implemented functionality | Evidence boundary |
|---|---|---|
| Public foundation | WPF dashboard, read-only Ethernet inventory, explicit JSON configuration and SQLite sessions | Foundation source, not a TCP engine |
| Preserved private TCP preview | Explicit Ethernet source/address and numeric IPv4/port; Start/Cancel; one bounded TCP connect; truthful success/failure presentation | Separately preserved uncommitted overlay and accepted ZIP; not integrated into public main |
| November 2 source reconstruction | Locked current-host publish of the sealed preview source | [Qualified evidence](docs/BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026), not clean-machine/runtime/release acceptance |

The [lineage record](docs/validation/FOUNDATION_LINEAGE_20261102.json),
[compatibility matrix](docs/COMPATIBILITY_MATRIX.md) and
[partial TCP Server 2019 result](docs/validation/TCP_PREVIEW_SERVER2019_20261101.json)
keep those identities distinct. [Project #2](https://github.com/orgs/Limited-Underground/projects/2)
owns live task status. For requirements, interfaces, security, testing and release
roles use the [reading map](CONTRIBUTING.md#current-handoff); for AI contributors
[AGENTS](AGENTS.md) is a short adapter to the same rules.

Documentation checks require only Python's standard library:

```text
python scripts/Check-Documentation.py --self-test
```

Build/test/package/app commands below are retained foundation procedures. Use the
[current build guide](docs/BUILD_AND_RECOVERY.md#locked-build-and-focused-verification)
and explicit current execution authority before choosing any such route.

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

Windows 11 and Server 2019/2022/2025 are target platforms, not a completed validation claim. Linux is future work; WPF itself is Windows-only. macOS has no current commitment. Phase 1 source and documentation are published in the [public repository](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer), with progress in the [private Project](https://github.com/orgs/Limited-Underground/projects/2). Source publication does not constitute a release or website publication. See [GitHub setup](docs/GITHUB_SETUP.md).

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
