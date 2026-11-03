# Compatibility matrix

## Current reading route

Use [the handoff](../CONTRIBUTING.md#current-handoff) for current scope and
[the recovery guide](BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026)
for the qualified source rebuild. OS claims are profile-specific:

| Evidence profile | Demonstrated scope | Unresolved boundary |
|---|---|---|
| October 15 public foundation | Recorded Windows host/local/USB and older Server 2019 foundation checks below | Does not qualify the later TCP overlay or inherit a fresh guest's user context |
| November 1 TCP preview | [Dated Server 2019 result](validation/TCP_PREVIEW_SERVER2019_20261101.json): 10.0.17763.3650 Standard Evaluation Desktop Experience; five executable gates, 86 synthetic WPF, 186 deterministic TCP and eight local-loopback assertions | Partial qualification; Administrator context, SQLite path failure, native non-admin/owner/Ethernet/realistic timeout gaps remain |
| November 2 source reconstruction | Locked current-host publish; no app execution | No new OS, activation, runtime, data or operator acceptance |
| Server 2022/2025 | No accepted TCP qualification in these records | Remain unqualified |

Evaluation and host-resource snapshots below are dated observations, not current
activation/expiry/resource checks. Old media, VM, download and cleanup approvals
are historical and grant no present operations. No fresh VM or OS probe was run.

## Retained historical record


Documentation support for a framework is distinct from tested application/package/capture support.

Current owner direction: screen control remains paused until the owner releases the desktop; background Phase 1 work is authorized. This checkpoint performs evidence, documentation and tracker work only; no new GUI, UAC, VM lifecycle or download activity occurred. Server 2019 has reached the desktop and passed all four executable gates; full interactive acceptance, export-content inspection, evidence export and cleanup remain pending. Prior Windows 11 host results remain valid; Phase 1 is open and Phase 2 has not started.

| Operating system | .NET/WPF basis | Portable application | Native capture | Npcap | Privileges and limits |
|---|---|---|---|---|---|
| Windows 11 x64 | Supported by Documentation | Build 26200 local and USB four-gate package checks and named workflows passed; fresh Windows 11 VM coverage unestablished | Needs Testing | Needs Testing | Medium-integrity launcher observed; copy-related USB contention demonstrated; broader release qualification pending; capture later |
| Server 2019 x64 | Supported by Documentation | Standard Evaluation Desktop Experience 17763.3650: four executable gates passed; interactive/evidence/cleanup gates pending | Needs Testing; highest feature-variation concern | Needs Testing | Standard user, medium integrity; no SDK/global runtime; disconnected offline evaluation; Core not qualified |
| Server 2022 x64 | Supported by Documentation | Needs Testing; isolated evaluation pipeline authorized | Needs Testing | Needs Testing | Owner-approved Desktop Experience baseline; capture privileges later |
| Server 2025 x64 | Supported by Documentation | Needs Testing; isolated evaluation pipeline authorized | Needs Testing | Needs Testing | Owner-approved Desktop Experience baseline; exact driver/package combinations unqualified |
| Linux | Core reuse objective | No application implementation | Future backend | Windows Npcap not applicable | Future UI, permissions, packaging, distribution matrix required |
| macOS | No current commitment | Unsupported by current WPF application | Not in scope | Not applicable | No support claim |

The Windows 11 row records bounded checks on one Windows 11 Pro build 26200 x64 host; it is not broad release qualification. The self-contained package passed all four executable gates from local and USB folders, and the named native session/configuration/export/error/close workflows passed. USB data storage passed separately. Historically, unchanged USB smoke failed with a concurrent copy, passed during an approved hold, then timed out after resumption. Subsequently, with no copy processes observed before/after, a fresh extraction of the same ZIP passed all four USB gates. Copy-related contention was demonstrated without isolating every storage mechanism or proving copy/migration success. Server 2019 now has separate clean-guest executable evidence; Server 2022/2025 still have no application execution evidence. See [current host checks](PHASE1_WINDOWS_HOST_CHECKS.md) and [Server 2019 results](validation/PHASE1_SERVER2019_RESULTS.json). Per-OS release acceptance requires actual self-contained package launch, read/write/session workflows, shutdown, and separately qualified capture/tests when implemented. The current host is not all four environments.

References: [official .NET 10 supported OS list](https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md), [WPF Windows desktop overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/), [Server Core overview](https://learn.microsoft.com/windows-server/administration/server-core/what-is-server-core).

The Server 2019 review-window observer failed to detect a visibly usable application. Exact task/process/session correlation and separate console observations support a cross-session limitation as an explanation; the precise cause is not proved. The GUI-progress receipt at 2026-10-16T01:39:23.3620000Z links the unchanged observer-only receipt and records seven passed narrow cases. Layout fit with scrolling was observed separately from the reported 1024x768 display-adapter resolution; effective scaling remains unverified. Ctrl+O canceled only an unsaved-changes warning, so native Open-picker cancellation and full grouped checklist completion remain unestablished. The separate background checkpoint at 2026-10-16T02:25:14.1791161Z links the original evidence and preserves later metadata-export UI completion, configuration save/load without an observed error, and the owner pause. Exported contents and configuration round-trip equivalence remain unverified. Earlier launcher failure, timeout and original observer acceptance flags are preserved.

See the [isolated Server test plan](PHASE1_SERVER_TEST_PLAN.md). Five protected preexisting VMs were verified unchanged at guest readiness. The receipt-owned Server 2019 trial reached its desktop with 3 GiB fixed RAM, 2 vCPUs, a 64 GiB dynamic disk and one disconnected Ethernet NIC. The first guarded start recorded 4.70 GiB available RAM; the 4.5 GiB guard still requires a fresh pass before future creation/start. The prior 3.7 GiB snapshot and Off state describe the completed storage-preparation checkpoint. The initial UEFI DVD boot failure and manual prompt recovery remain historical evidence. The unchanged ZIP passed smoke, storage, render and real-window/dispatcher/closure in 3.1960218, 0.3576986, 0.8068639 and 1.0698336 seconds, all exit code 0 within unchanged 60-second deadlines. This is a standard-user result on offline Standard Evaluation Desktop Experience 17763.3650 with image-provided November 2022 hotfixes; current production patching or activation is not established. The eight interactive checklist items, evidence export and cleanup remain pending.

Server 2022 is paused at 3,189,714,944 of 5,044,094,976 bytes with its partial preserved; Server 2025 has not started. Supported cache and Windows component cleanup completed, including a separately allowlisted 23.85 GiB build-download cache cleanup. Media copy to internal NVMe completed with full source/destination SHA-256 verification and the original retained. VM relocation to internal SATA SSD completed with the trial Off at that historical checkpoint, internal installation/answer media attached and all five preexisting VMs verified unchanged. The initial parameter-conversion failure occurred before storage copying and was resolved by a guarded retry; its receipt is retained. This preparation issue did not involve application execution. Clean Server evidence applies only to that Server baseline; fresh Windows 11 VM coverage is unestablished rather than an added mandatory gate. Current Windows 11 host results remain valid; broader production/release qualification is separate.
