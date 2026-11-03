# Phase 1 acceptance

## Current reading route

This is the retained Phase 1 foundation acceptance checklist, not a current claim
that the TCP preview or all target OSs are accepted. The
[current handoff](../CONTRIBUTING.md#current-handoff) owns milestone/next-action
facts; [compatibility](COMPATIBILITY_MATRIX.md) separates source/OS profiles.

The unpublished TCP overlay has retained 41 foundation, 186 deterministic TCP and
86 actual WPF-control checks, with eight real loopback assertions separate.
The [November 1 Server 2019 result](validation/TCP_PREVIEW_SERVER2019_20261101.json)
passed five executable gates and 439 accepted package-file hashes but remains
**PARTIALLY QUALIFIED — SPECIFIC GAPS**. It does not inherit the older guest's
standard-user evidence. The [November 2 qualified reconstruction](BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026)
closes only the declared isolated current-host source-publish gap, not runtime,
data, whole-package equality or release acceptance.

Remaining gates include SQLite long-path diagnosis, non-admin native workflows,
owner acceptance, physical Ethernet/source behavior, realistic timeout/cancellation
and Server 2022/2025. No defensible release percentage is available. Old task
statuses, “no protocol traffic” Phase 1 statements and lifecycle grants below
apply to their dated foundation context; no current execution authority follows.

## Retained historical record


Phase 1 is the portable desktop foundation only. Implementation and offline host checks were completed on October 15, 2026. Source/build checks, extracted-package checks, interactive workflows, target-OS qualification and owner visual acceptance are separate layers. Phase 1 overall remains In Progress pending acceptance.

| Criterion | Evidence required | Status |
|---|---|---|
| WPF shell preserves dense approved layout and identity | Actual WPF RenderTargetBitmap at 1536x1024 visually inspected; offline layout assertions at 1280x800 and 1536x1024; 14 native workflow groups; explicit owner dashboard acceptance. | Phase 1 dashboard accepted by owner |
| Synthetic versus unavailable/live data is explicit | Empty initial state, opt-in demo, unavailable protocol rows, synthetic adapter and banner assertions. | Host checks passed |
| Ethernet inventory and stable selection | Read-only inventory and stable identifiers; explicit selection, refresh, session/configuration restoration and missing-adapter cases checked. | Current-host cases passed; no physical adapter reconfiguration/removal performed |
| No interface-routing or capture guarantee implied | UI/capability text and independent source review. | Source review passed |
| JSON configuration/session metadata round trip | Configuration persistence, limits, failed replacement preservation; native save/load/cancel and export checked. | Current-host storage and interactive cases passed |
| SQLite sessions reopen correctly | Parameterized round trip, replacement, transaction rollback, canceled/future/oversize save preservation, identity mismatch rejection. Packaged native SQLite round trip passed separately. | Offline checks passed |
| Unknown/malformed files do not overwrite valid state | Corrupt SQLite and future versions rejected; rejected overwrites preserve prior database/configuration contents. | Tested cases passed; not an exhaustive hostile-file qualification |
| Writable location explicit; read-only failure clear | Explicit USB data storage; native Save As read-only refusal separately from configuration/SQLite failed-write preservation checks. | Named current-host storage cases and subsequent four USB package gates passed |
| Bounded history and dropped-entry accounting | Smoke checks limit 10, newest-entry retention, demo-aware bound and explicit discarded count. | Offline checks passed |
| Core has no WPF/Windows dependency | net10.0 project graph and independent source review. | Source/build checks passed; Linux execution untested |
| Logs exclude secrets and uncontrolled exception data | Fixed-message memory-only operation diagnostics; sanitized UI errors reviewed. | Source review passed |
| Cancellation/shutdown and storage errors handled | Native canceled dialogs, invalid inputs retaining prior state, unsaved-close Cancel/discard, restart and real-window clean closure checked; busy close guard reviewed. | Named current-host checks passed |
| Build and foundation runner pass | Release build 0 warnings/errors; 41 checks passed with default fixtures and again with explicit USB storage fixtures. | Passed |
| Self-contained win-x64 package executes | Final unchanged package passed four local gates, all four USB gates after no copy processes were present, and all four clean Server 2019 executable gates. Each retained a 60-second deadline; USB real-window startup took 2.3335344 seconds and Server 2019 took 1.0698336 seconds. Earlier active/held/resumed smoke failures/pass preserved. | Local, USB and clean Server 2019 executable checks passed; Server interactive/evidence/cleanup gates pending |
| Windows 11, Server 2019/2022/2025 qualification | Separate environment evidence required under the Server test plan. Server 2019 Standard Evaluation Desktop Experience 17763.3650 reached the desktop and passed the four executable gates as a standard user. | In Progress; Server 2019 interactive/evidence/cleanup pending; Server 2022/2025 Needs Testing |
| Phase 1 styling and owner acceptance | Owner explicitly accepted current dashboard and light styling for Phase 1; approved name and attribution. | Phase 1 visual acceptance complete; official brand assets/future theme decisions remain separate |

## Evidence and reproduction

- `scripts/Test.ps1` performs locked normal restore, Release build, and 41 storage/model/adapter checks on Windows. The same runner also passed with an explicitly selected USB fixture root.
- `scripts/Publish.ps1 -OutputName win-x64-review1` produced a self-contained runtime-version-pinned ZIP. All normal and RID-specific lockfiles are retained.
- A subsequent `dotnet restore ProtocolLatencyAnalyzer.sln --locked-mode` succeeded, establishing that publish does not invalidate normal-build locks.
- `scripts/Verify-Package.ps1 -OutputName win-x64-review1` checked the ZIP hash, extracted a fresh copy, and ran all three offline validation modes. Each exited 0. Detailed results and synthetic PNG are beneath `.artifacts/validation/win-x64-review1`.
- The original delivery package was `ProtocolLatencyAnalyzer-0.1.0-win-x64-phase1.zip`. Subsequent feedback and timeout investigation are retained as historical evidence. The final local host candidate is `ProtocolLatencyAnalyzer-0.1.0-win-x64-phase1-validated-local.zip`, checksum `89b17ee349f72ee4698f52d5ec976043917f1bf7a48f1101aac120ee4535b0d9`. It passed all four executable gates; real-window startup/render/dispatcher/closure took 2.296 seconds. See [current host checks](PHASE1_WINDOWS_HOST_CHECKS.md) and [sanitized current results](validation/PHASE1_WINDOWS_HOST_RESULTS.json).
- The same immutable ZIP passed all four executable gates in a clean, disconnected Server 2019 Standard Evaluation Desktop Experience guest, build 17763.3650. Smoke, storage, render and real-window/dispatcher/closure took 3.1960218, 0.3576986, 0.8068639 and 1.0698336 seconds respectively; each exited 0 within its unchanged 60-second deadline. Execution used a non-admin medium-integrity interactive session with no SDK or global .NET runtime installed. See [sanitized Server 2019 results](validation/PHASE1_SERVER2019_RESULTS.json). GUI is paused by the owner to keep the screen free; full interactive acceptance, export-content inspection, evidence export and cleanup remain pending.
- The review-window observer failed to detect a visibly usable application. Exact task/process/session correlation and console interaction support a cross-session observation limitation as an explanation; the precise cause is not proved. The observer-only receipt and its original acceptance flags remain unchanged. The GUI-progress receipt at 2026-10-16T01:39:23.3620000Z links that reconciliation and records seven passed narrow cases. Ctrl+S directory-picker and Ctrl+E export-dialog cancellations preserved state; Ctrl+N and Ctrl+O canceled only unsaved-changes warnings. Native Open-picker cancellation remains untested, so no whole checklist item is claimed complete. The separate background checkpoint at 2026-10-16T02:25:14.1791161Z links the original evidence by hash and preserves later metadata-export UI completion, configuration save/load without an observed error, and the owner pause. Exported contents, configuration round-trip equivalence, effective display scaling and the remaining workflows remain unverified. Original launcher-failure/timeout evidence is preserved.
- Independent source review resolved API integration, UI blocking, configuration limit, session-ignore, and bounded logging findings. Visual review found and corrected narrow table columns and excessive spacing before the review candidate.
- Historical intake files remained byte-identical locally and are excluded from source publication. Sanitized package results are committed in [PHASE1_HOST_RESULTS.json](validation/PHASE1_HOST_RESULTS.json); local paths, caches, ZIPs and database fixtures are not published.

No protocol traffic, packet capture, driver operations, privileged helper, or offline capture-file analysis was implemented or tested. GitHub repository/Project creation and this Phase 1 source publication were separately authorized by the owner; see GITHUB_SETUP.md. No release or website publication occurred. Local portable packaging and source publication do not establish product or operating-system acceptance.

## Tracker interpretation

Issue #1 is complete for the reusable core/configuration/session task scope; Linux execution remains untested. Issue #2's Phase 1 dashboard scope is complete following explicit owner acceptance of the current dashboard/light styling and the prior 14 native workflow groups. This does not approve a final official brand identity. Issue #3's current-host local and USB package gates and clean Server 2019 executable gates passed; completion of the Server interactive/evidence/cleanup gates remains pending. The earlier approved failure/pass/failure comparison demonstrates copy-related USB contention, and the unchanged package subsequently passed all four USB gates with no copy processes present. Issue #4 remains In Progress: Server 2019 has desktop and executable evidence, while its interactive/evidence/cleanup gates and Server 2022/2025 qualification remain pending. Later phases remain Todo. Phase 1 remains open; Phase 2 has not started.

## Owner feedback follow-up

The dashboard now shows connection state and qualified adapter suggestions, with full details collapsed by default. File commands moved into a File menu; configuration is under Tools > Settings. See [follow-up evidence](PHASE1_FEEDBACK.md) and [sanitized package results](validation/PHASE1_FEEDBACK_RESULTS.json). The owner subsequently accepted the current dashboard/light styling for Phase 1. Other operating systems still require qualification.

## Isolated Server evaluation gate

The owner resumed bounded Server qualification, then directed cleanup of internal storage and relocation of evaluation media/VMs to internal SSDs before continuing. Internal relocation is complete. The Server 2019 trial subsequently reached the desktop and passed all four executable gates. Screen control remains paused until the owner releases the desktop; background Phase 1 work is authorized. This checkpoint performs evidence, documentation and tracker work only; no new GUI, UAC, VM lifecycle or download activity occurred. Full standard-user interactive acceptance, export-content inspection, evidence export and receipt-owned cleanup remain pending. Prior Windows 11 host passes remain valid.

The owner approved Desktop Experience and official Microsoft trial downloads for Server 2019/2022/2025, isolated VM qualification, and deletion of only this project's newly created evaluation resources afterward. Follow [PHASE1_SERVER_TEST_PLAN.md](PHASE1_SERVER_TEST_PLAN.md). All five preexisting VMs remain protected and were verified unchanged at guest readiness. The receipt-owned Server 2019 trial retains 3 GiB fixed RAM, 2 vCPUs, a 64 GiB dynamic disk and one disconnected Ethernet NIC. Its first successful guarded start recorded 4.70 GiB available RAM; each future creation/start still requires a fresh result of at least 4.5 GiB. The prior 3.7 GiB snapshot was a storage-preparation start blocker, not an application failure. ISO inspection selected Standard Evaluation Desktop Experience 10.0.17763.3650. The initial UEFI DVD boot failure and owner-assisted prompt recovery remain recorded; installation progressed from the earlier 21% checkpoint to a running desktop. The guest baseline is build 17763.3650 with three image-provided November 2022 hotfixes, no added updates, and recorded offline evaluation status; it is not a current patched or activated production baseline. Server 2022 remains paused at 3,189,714,944 of 5,044,094,976 bytes with its partial preserved; Server 2025 has not started.

Supported disposable-cache cleanup and Windows component cleanup are complete, including a separately allowlisted 23.85 GiB build-download cache cleanup. The verified storage layout uses internal NVMe for media and internal SATA SSD for the VM. Media copy to internal NVMe completed with full source/destination SHA-256 verification and the original retained. The VM relocation to internal SATA SSD completed with the trial Off at that historical checkpoint, internal installation/answer media attached and all five preexisting VMs verified unchanged. The initial parameter-conversion failure occurred before storage copying and was resolved by a guarded retry; its receipt is retained. This preparation issue did not involve application execution. Subsequent Server 2019 execution used the unchanged package and deadlines. Clean Server evidence applies to that specific baseline, alongside valid current Windows 11 host checks. Fresh Windows 11 VM coverage remains an unestablished limitation rather than a new mandatory gate; broader production/release qualification is separate. Phase 1 remains open and Phase 2 has not started.
