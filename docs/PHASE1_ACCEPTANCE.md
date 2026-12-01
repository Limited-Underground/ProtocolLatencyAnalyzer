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
- Sanitized package results are committed in [PHASE1_HOST_RESULTS.json](validation/PHASE1_HOST_RESULTS.json); private source, cache, package and database artifacts remain outside the public repository.

No protocol traffic, packet capture, driver operations, privileged helper, or offline capture-file analysis was implemented or tested. GitHub repository/Project creation and this Phase 1 source publication were separately authorized by the owner; see GITHUB_SETUP.md. No release or website publication occurred. Local portable packaging and source publication do not establish product or operating-system acceptance.

## Tracker interpretation

Issue #1 is complete for the reusable core/configuration/session task scope; Linux execution remains untested. Issue #2's Phase 1 dashboard scope is complete following explicit owner acceptance of the current dashboard/light styling and the prior 14 native workflow groups. This does not approve a final official brand identity. Issue #3's current-host local and USB package gates and clean Server 2019 executable gates passed; completion of the Server interactive/evidence/cleanup gates remains pending. The earlier approved failure/pass/failure comparison demonstrates copy-related USB contention, and the unchanged package subsequently passed all four USB gates with no copy processes present. Issue #4 remains In Progress: Server 2019 has desktop and executable evidence, while its interactive/evidence/cleanup gates and Server 2022/2025 qualification remain pending. Later phases remain Todo. Phase 1 remains open; Phase 2 has not started.

## Owner feedback follow-up

The dashboard now shows connection state and qualified adapter suggestions, with full details collapsed by default. File commands moved into a File menu; configuration is under Tools > Settings. See [follow-up evidence](PHASE1_FEEDBACK.md) and [sanitized package results](validation/PHASE1_FEEDBACK_RESULTS.json). The owner subsequently accepted the current dashboard/light styling for Phase 1. Other operating systems still require qualification.

## Isolated Server evaluation gate

Server 2019 Standard Evaluation Desktop Experience build 17763.3650 reached
the desktop with three image-provided November 2022 hotfixes. The unchanged
package passed all four executable gates as a standard user within their
existing deadlines. This offline evaluation baseline is not a current patched
or activated production baseline. Interactive workflows, evidence export and cleanup
are still incomplete. The owner has paused screen and VM work; no further guest
operation is implied by this record.

Server 2022 and 2025 evaluation media passed local receipt-based length and
SHA-256 checks. No published vendor digest was compared. Media custody does
not establish vendor authenticity, installation, execution or operating-system
qualification. Both operating-system qualifications remain pending. Retain the
exact media and resource identities in private recovery receipts, and follow
the [isolated Server test plan](PHASE1_SERVER_TEST_PLAN.md) when the owner
resumes screen and VM work.

## Development resume — October 28, 2026

The owner explicitly resumed bounded host-only development, preserving separate phase decisions and prohibiting commits, pushes, merges, deployments, hardware operations and GitHub status changes. Existing issue #3 (portable packaging and host validation) supplied the scope for a publish-output preservation defect: archive collisions were checked after SDK execution and checksum sidecars were not checked at all.

The isolated detached worktree `.artifacts/development/publish-preservation-20261028/worktree`, based on `5abeb7f67cb46a53263acdce25f86661b91213f0`, contains the uncommitted fix in `scripts/Publish.ps1` and focused `scripts/Test-PublishPreflight.ps1`. Seven cases passed: file and directory collisions at publish/ZIP/checksum destinations fail before SDK execution, preserve hashes and create no sibling outputs; a fresh name reaches the mocked publish boundary. The original script failed the archive-collision regression. Independent review found no actionable findings. Whitespace checks passed. These checks do not rebuild or qualify the application; accepted foundation/host/USB/Server evidence was not repeated. Concurrent publishers and atomic publication remain outside this fix.

GitHub issue descriptions were read successfully; Project field readback was blocked by an API rate limit, so live board fields were not reconfirmed. No GitHub mutation occurred. The six preexisting documentation paths were preserved with a baseline patch, CONTRIBUTING copy and SHA-256 manifest under the task directory. Existing historical worktrees remain untouched. Source changes, regression fixtures, logs, review notes, patch and hashes are retained there; do not clean this ignored directory as disposable build output.

Phase 1 remains In Progress; core/storage and dashboard are implemented, while Server 2019 interactive/evidence/cleanup and Server 2022/2025 qualification remain open. Phase 2 subset/defaults and its test plan still need an explicit decision. No defensible whole-product completion percentage follows from the unequal phase/issue counts. Next executable development step: approve the exact issue #5 active subset/defaults and bounded test plan, or explicitly release the existing screen/VM pause for remaining #3/#4 qualification. The packaging fix remains available for integration review without committing or merging it.

## Issue #5 preparation — October 28, 2026

The owner requested bounded requirements and implementation preparation only. The [issue #5 proposal](PROTOCOL_CAPABILITIES.md#issue-5-proposal--october-28-2026--awaiting-owner-approval) recommends TCP connect only for the initial active scope and defines one headless executor/test slice, exact defaults, source/measurement semantics, an eight-file implementation allowlist and deterministic plus opt-in disposable-loopback acceptance. No active protocol currently exists or has active-measurement validation. Independent requirements review found the proposal ready for approval, with connect-timeout versus inventory scope and actual resource quiescence explicitly separated. Implementation remains blocked pending owner approval; Phase 1 and issue #5 are not closed. No production code, runtime tests, network probes or GitHub status changes occurred.

The prior packaging fix and all seven checkpoint manifest hashes were verified unchanged. Its isolated detached worktree remains retained. All writes paused for STORAGE REVIEW's capture, then resumed after explicit release. STORAGE REVIEW reported independently verified D: checkpoint `20261028T122828Z-393cf907` (406 files / 229 directories) with the historical Temp worktree working-byte custody gap retained. That checkpoint precedes this proposal and does not cover these later documentation edits; request a later coordinated checkpoint rather than implying coverage. Current preparation evidence is retained under `.artifacts/development/issue5-scope-20261028`.

## Issue #5 headless implementation — October 28, 2026

The owner explicitly approved and directed the existing TCP-only IPv4 eight-file slice. The [approved protocol scope and implementation checkpoint](PROTOCOL_CAPABILITIES.md#implementation-checkpoint--october-28-2026) now records the headless request/result contract, explicit source bind, one-attempt executor, monotonic timing, cancellation/deadline/error/evidence handling and focused tests. No UI, persistence, new protocol or external-network trial was added.

Source base remains `5abeb7f67cb46a53263acdce25f86661b91213f0`. The implementation is uncommitted in the retained isolated task worktree, with task evidence under `.artifacts/development/issue5-implementation-20261028` in the authoritative base checkout. Its baseline patch separates inherited documentation changes from the new slice. The packaging fix remains separate and unmodified; the original dirty documentation is preserved.

Validation: locked restore and Release solution build passed with zero warnings/errors; all 41 existing foundation regressions and 186 deterministic TCP checks passed; the explicitly opt-in local-loopback run also passed 8 checks. The loopback invocation exercised the existing explicit storage-root behavior. Independent end-to-end review has no remaining actionable findings after correction of post-connect endpoint-error classification. No package/USB/GUI/Server matrix was rerun. Original Phase 1 acceptance remains In Progress, issue #5 remains open, and no release-readiness percentage is implied.

Next task: separately scope the desktop's explicit start/cancel/results integration and typed measurement persistence/export, or resume remaining Phase 1 OS qualification only under its existing screen/VM/resource authority. Source integration/publication remains separately gated; this task performs no commit, merge, push or GitHub status change. Prior D: backup checkpoints do not cover this new implementation; STORAGE REVIEW must capture this new stable checkpoint before backup completion is claimed.

## Latest TCP desktop checkpoint — October 28, 2026

The owner approved the exact eight-file TCP desktop integration and required a verified backup before execution. STORAGE REVIEW independently verified D: checkpoint `20261028T173331Z-3fc31cdd` (510 files, 250 directories, 12,398,012 bytes; source/evidence hashes, seals and copied Git checks passed) and explicitly released the hold. The approved integration was then completed in this existing detached implementation worktree based on `5abeb7f67cb46a53263acdce25f86661b91213f0`.

The existing Active Tests interface now supports explicit Ethernet adapter/source-address, numeric target/port, configurable 3000 ms timeout within 100..10000, Start, Cancel and transient results. A failure never displays zero milliseconds. One persistent executor and generation/session/closed guards prevent overlap or stale completion; Cancel stays usable. Closing during a run cancels and defers closure until cleanup, then preserves the existing close/discard flow. Measurements do not alter session/configuration/export/event/dirty state. No additional protocol, engine/storage/dependency change, external scan or unrelated redesign was made.

Results: Release solution build 0 warnings/errors; 41 foundation + 186 TCP + 86 desktop checks passed. The affected existing WPF smoke/demo/layout mode also passed. Actual WPF controls/bindings/layout and STA dispatch were exercised with offline synthetic execution; screenshot reviewed at 1536x1024, layout also asserted at 1280x800. Independent code/test/lifecycle review has no open material findings after cancellation/late-result and truthful-status corrections. No full package/USB/Server matrix or real Ethernet trial was repeated.

All changes are uncommitted. The headless engine and packaging patches/evidence remain preserved; desktop baseline copies, delta patch, source/evidence hashes, review, screenshot and logs are retained under `.artifacts/development/tcp-desktop-20261028` in the authoritative base checkout. Earlier mutable status paragraphs remain historical. This checkpoint supersedes their desktop-not-implemented statements, without closing Phase 1 OS acceptance or issue #5.

Next executable release work: validate a newly packaged candidate's changed UI under an explicit package/test scope, then remaining target-OS/interactive/evidence gates under their existing authority. Measurement persistence/export and other protocols require separate scope. No commit, merge, push, deployment or GitHub status update was performed. The verified D: checkpoint precedes desktop edits; a later coordinated desktop delta is required before claiming these changes backed up.

## Current-host TCP package checkpoint — October 29, 2026

Existing issue #3 / Project #2 was selected for bounded local packaging and current-host validation. Status changed Blocked -> In Progress before work and returned to Blocked afterward; both were read back. No duplicate task was created and no original acceptance criterion was marked complete without evidence. Issue body evidence was saved through the signed-in browser after the connector denied mutation (403 Resource not accessible by integration); independent connector readback confirmed the new checkpoint/hash. Project status was independently refreshed and confirmed Blocked. Issues #4/#5 and all existing child identities remain unchanged.

Candidate `ProtocolLatencyAnalyzer-0.1.0-win-x64-tcp-preview-20261029-r2.zip`: 66,743,668 bytes, 439 archived files, SHA-256 `66bb169b749de0ee3f70339a0798c7edea4f49c2d9035b86a01c06d7ceea6c13`. Every extracted archived-file hash matches. Required application/native SQLite/documentation/notices are present; Core/WPF10.0.13 included. The initial draft remains preserved as superseded. The ZIP is local and immutable, not a release publication; it predates these closeout notes.

Packaging corrections: integrated the previously reviewed output/ZIP/checksum collision guards; included the existing portable CONTRIBUTING entrypoint while removing its unavailable internal recovery link from this copy; staged exact vendor notices inside the candidate rather than rewriting tracked source; reused the selected NuGet cache. Optional verifier ValidationName and explicit StorageDirectory preserve previous attempts without silently moving data or changing deadlines. No application, storage, desktop, dependency or lockfile source changed.

Validation: 7 publish-preservation cases, 5 verifier path/receipt guards, 4 extracted executable gates and 86 extracted-package STA/WPF checks passed. The four-gate run used an explicitly shorter new synthetic storage root under the existing 60-second deadlines. Startup/dispatcher/closure took 1.1208816 seconds. The unchanged 41 foundation and 186 TCP evidence was reused, not claimed as newly run. Normal locked restore after RID publish passed. Two publishes have matching app/Core/Infrastructure/native-SQLite binary hashes; deterministic ZIP or an independent clean rebuild is not established. Independent security/integration/test review passed within the bounded scope.

Retained limitation: original default-path storage validation failed where the expected session filename was 266 characters. The SAME immutable package passed with an explicitly shorter root. This supports a path-depth constraint without proving precise native causality; long paths remain unqualified. Original failing/partial results and all later comparisons remain preserved. This limitation is not waived by a short-path pass.

No second/third task was started: original issue #3 Server 2019 interactive/session/configuration/error/export/cleanup requirements and issue #4 Server 2022/2025 Desktop Experience qualification remain under the explicit screen/VM pause. The newly changed package has no Server qualification; prior four Server 2019 executable passes belong to the earlier immutable package. Each future target needs exact OS/build/patch/standard-user/self-contained startup, storage/workflow/UI/closure evidence, protected-resource checks, evidence export and receipt-owned cleanup. Current-host success does not qualify a clean machine or other OS.

Actual Ethernet acceptance remains blocked pending a named authorized source adapter/address and target IPv4:port/test plan. No endpoint was invented, port range swept, network configuration changed or external probe performed. Issue #5 owner acceptance and issue #10 release/publication gates remain open. No production deployment, commit, merge or push occurred.

Task evidence is retained under `.artifacts/development/v1-preview-20261029` in the authoritative base checkout, including source baselines, package manifests, failed and passed receipts, review, GitHub proof and patch hashes. No cleanup was performed; superseded ZIP, generated fixtures, extracted candidate, source/evidence and existing worktrees remain preserved. New package/source backup remains separate STORAGE REVIEW work; earlier verified headless backup does not cover this package.

## Fresh Server 2019 guest baseline — October 29, 2026

A separate clean Windows Server 2019 Standard Evaluation guest with Desktop Experience was installed from the preserved Microsoft evaluation ISO using normal Windows Setup. Authenticated PowerShell Direct inspection verified build **17763.3650**, `ServerStandardEval` / `InstallationType=Server`, completed Setup/OOBE and matching guest/Hyper-V identity. Host and guest Ethernet remained disconnected. The prior guest and failed installation disk remain preserved; protected VM states and uptimes were unchanged.

The guest has 2 vCPUs, 3 GiB fixed RAM, a new 64 GiB dynamic disk, Secure Boot enabled and automatic checkpoints disabled. At inspection, guest available RAM was approximately **1.77 GiB** and C: free space **53.33 GiB**. Evaluation status was **initial grace (OOBGrace, status 2)** with 14,392 minutes remaining, approximately ten days. `slmgr /xpr` reported initial grace ending November 8, 2026 at 11:10:39 AM in the guest's Pacific time zone. This is not an activated 180-day evaluation or a currently patched production baseline. No activation, rearm, clock, network or firewall change was performed.

The retained Administrator credential was stored using Windows DPAPI with restricted private ACLs; a separate connection using that persisted credential verified usable PowerShell Direct access. The owner also retains the password. Exact identities, encrypted credential, custody metadata, baseline results, Windows Setup logs and hashes are private local recovery evidence. Private D: backup custody remains pending and no new verified checkpoint is asserted.

**Scope of this acceptance:** clean offline guest baseline for a short qualification window only. No PLA package has been transferred, installed or executed on this new guest; prior guest application results do not transfer to it. Existing application gates, actual WPF workflows, standard-user testing, package integrity and release/owner acceptance remain separate. Next executable qualification work is the existing self-contained TCP preview package's approved synthetic/offline Server 2019 gates, within the remaining grace window and its task authority.

## Offline TCP preview qualification — November 1, 2026

**PARTIALLY QUALIFIED — SPECIFIC GAPS.** The unchanged `ProtocolLatencyAnalyzer-0.1.0-win-x64-tcp-preview-20261029-r2.zip`, SHA-256 `66bb169b749de0ee3f70339a0798c7edea4f49c2d9035b86a01c06d7ceea6c13`, ran on the separately prepared Windows Server 2019 Standard Evaluation Desktop Experience 17763.3650 guest. Network remained disconnected. This candidate/guest evidence is separate from historical foundation-package passes.

Five packaged gates passed under the original 60-second deadlines: model/layout 2.471 s, short-path SQLite/configuration 0.347 s, render 0.837 s, real-window startup/dispatcher/clean closure 0.665 s, and TCP UI 0.836 s. The TCP UI mode passed 86 actual WPF-control assertions with synthetic inventory/executor, including explicit configuration, Start/Cancel, unavailable failed latency, overlap/stale completion and closing guards. The preserved synthetic Active Tests screenshot is not an Ethernet measurement.

A separately compiled validation fixture reused existing TCP tests and the exact accepted Core/Infrastructure/native SQLite assemblies with the packaged runtime; it did not rebuild or modify the preview. It passed 186 deterministic TCP checks and eight real guest-local socket assertions across two connections; a separate refusal observation returned `ConnectionRefused`, unavailable connect latency and settled executor state. Timeout/cancellation remain controlled deterministic coverage, not realistic-network acceptance. Connect success proves a TCP handshake, not service health or physical egress.

All 439 accepted package files retained matching hashes; only the expected synthetic screenshot was added below the app's validation directory. Two extra sequential startup/close cycles passed in 0.705/0.637 s with sampled working sets approximately 75/72 MiB and sampled CPU time 703/656 ms. No owned app/fixture processes remained. No recent crash/hang/runtime events were observed in the bounded guest event query. Initial evaluation grace was approximately 7.6 days; no activation or network/configuration changes occurred.

Retained harness mistakes: first storage/render roots lacked the application's required `.artifacts` segment; those rejected invocations are not product defects. Corrected fixture paths passed. Separate host and guest path probes both showed managed creation passing at 240/259/260/266/280-character session paths, while the accepted repository round trip passed at 240 and returned **SQLite error 14** at the longer tested paths. This localizes the limitation to SQLite-backed path operations, not ZIP extraction or a blanket managed-file limit. Exact native stage and boundary remain unproved. No silent relocation, path-policy change or speculative backend correction was adopted.

Remaining acceptance: standard-user native interactive save/open/configuration/export/failure workflows, operator review, actual Ethernet/source/egress qualification, realistic timeout/in-flight cancellation, and Server 2022/2025. No full OS/release acceptance or Done transition. Next engineering action: isolate SQLite path/journal boundary and prepare a bounded storage failure/path-handling correction separately from the immutable package, then finish the existing non-admin checklist.

Tracking: existing Project #2 task PLA-0011 (item 286303918), parent #4 and packaging #3. Connector comment write returned HTTP 403; signed-in browser updated PLA-0011 evidence and status Todo → In Progress → Blocked, with readback. Parent issues remain open. Private evidence and `CHATGPT_REVIEW_EXPORT.txt`: `.artifacts/lab/tcp-qualification-20261101`. Existing dirty work, guest fixture and original failures retained; no cleanup, VM lifecycle action, D: backup custody change, commit, push, merge or public release.
