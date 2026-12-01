# GitHub setup and Phase 1 source publication

## Current reading route

The repository's stable [Project #2](https://github.com/orgs/Limited-Underground/projects/2)
route owns live tasks/dependencies; source records own engineering facts.
The [current handoff](../CONTRIBUTING.md#current-handoff) governs freeze and exact
review/publication gates. PR #13 is existing dated review history; this document
does not assert its live status. No remote query or GitHub mutation was performed
for this maintenance task.

Original issue totals, statuses, visibility, background-work permissions and VM
grants below describe the October setup period. They are not a current live
snapshot or standing permission to commit, push, change status, download media
or operate/delete VMs. Later edits require the exact coordinator review/release.

## Retained historical record


Owner-authorized source publication and tracker reconciliation: October 15, 2026.

- Public Apache-2.0 repository: https://github.com/Limited-Underground/ProtocolLatencyAnalyzer
- Default branch: main; source history preserves the existing repository license commit.
- Public Project (owner-confirmed October 25, 2026): https://github.com/orgs/Limited-Underground/projects/2
- Six phase milestones, ten repository issues and ten linked Project items.
- Status options: Todo, In Progress, Blocked, Done.
- Phase and Validation fields distinguish implementation, host checks, target-OS testing and owner review.

| Issue | Status | Validation / remaining work |
|---|---|---|
| #1 Reusable core, configuration and sessions | Closed / Done | Accepted for this task scope using source/build and 41 checks, repeated with explicit USB storage fixtures; Linux execution untested |
| #2 WPF dashboard foundation | Complete / Done scope | Owner accepted current dashboard/light styling for Phase 1; 14 native workflow groups passed; final official brand identity remains separate |
| #3 Portable packaging and host validation | Open / In Progress | Validation: Needs target OS testing, confirmed by remote readback. Current-host gates/workflows and clean Server 2019 executable gates passed; Server interactive/evidence/cleanup gates pending |
| #4 Target operating-system acceptance | Open / In Progress | Validation: Needs target OS testing. Server 2019 desktop and four executable gates verified; its interactive/evidence/cleanup gates and Server 2022/2025 qualification pending; fresh Windows 11 VM coverage unestablished, current host results valid |
| #5-#10 Later phases | Open / Todo | Existing scope and approval gates retained |

Project totals remain 2 Done, 2 In Progress and 6 Todo. Issue #3 Validation now reads Needs target OS testing, confirmed by remote readback, reflecting clean Server 2019 executable evidence. Both #3 and #4 remain open / In Progress; the update does not close either task. Phase 1 milestone remains open. A closed implementation task does not establish overall Phase 1 acceptance, compatibility on another OS, or owner acceptance.

The owner resumed bounded Phase 1 Server qualification, then requested internal-drive cleanup and relocation of evaluation resources to internal SSDs before continuing. Internal relocation is complete. Server 2019 has since reached the desktop and passed all four executable gates. Screen control remains paused until the owner releases the desktop; background Phase 1 work, including GitHub updates, is authorized. This checkpoint performs evidence, documentation and tracker work only; no new GUI, UAC, VM lifecycle or download activity occurred. Full interactive acceptance, export-content inspection, evidence export and receipt-owned cleanup remain pending. Issue #4 remains In Progress; Server 2022/2025 still need testing and no prior host result is superseded.

Server evaluation preparation validated elevated read-only Hyper-V access and protected five preexisting VMs, which were also verified unchanged at guest readiness. The receipt-owned Server 2019 trial reached the desktop with 3 GiB fixed RAM, 2 vCPUs, a 64 GiB dynamic disk and one disconnected Ethernet NIC. Its first successful guarded start recorded 4.70 GiB available RAM; the unchanged 4.5 GiB creation/start guard applies to every future creation/start. The prior 3.7 GiB snapshot and Off state describe the completed storage-preparation checkpoint. Server 2019's official ISO completed length/hash validation and inspection selected Standard Evaluation Desktop Experience 10.0.17763.3650. The initial UEFI DVD boot failure and manual prompt recovery remain historical evidence. On the installed 17763.3650 baseline, the unchanged ZIP passed smoke, storage, render and real-window/dispatcher/closure in 3.1960218, 0.3576986, 0.8068639 and 1.0698336 seconds, all exit code 0 within unchanged 60-second deadlines. Execution used a standard user with medium integrity, no SDK/global runtime and an offline evaluation baseline with image-provided November 2022 hotfixes. This does not establish current production patching, activation or complete OS acceptance. See [sanitized Server 2019 results](validation/PHASE1_SERVER2019_RESULTS.json).

The review-window observer failed to detect a visibly usable application. Exact task/process/session correlation and console observations support a cross-session limitation as an explanation; the precise cause is not proved. The GUI-progress receipt at 2026-10-16T01:39:23.3620000Z links the unchanged observer-only receipt and records seven passed narrow cases. Ctrl+S directory-picker and Ctrl+E export-dialog cancellations preserved state; Ctrl+N and Ctrl+O canceled only unsaved-changes warnings, leaving native Open-picker cancellation and whole-checklist completion unestablished. Initial layout, session save and truthful demonstration/disconnected-adapter labels were observed. The separate background checkpoint at 2026-10-16T02:25:14.1791161Z links the original evidence by hash and records later metadata-export UI completion, configuration save/load without an observed error, and the owner pause. Exported contents and round-trip equivalence remain unverified. Earlier launcher-failure/timeout evidence and original observer flags are preserved. These partial observations do not close issues #3/#4 or Phase 1.

Server 2022 is paused at 3,189,714,944 of 5,044,094,976 bytes with its partial preserved; Server 2025 has not started. Supported cache and Windows component cleanup completed, including a separately allowlisted 23.85 GiB build-download cache cleanup. Media copy to internal NVMe completed with full source/destination SHA-256 verification and the original retained. VM relocation to internal SATA SSD completed with the trial Off at that historical checkpoint, internal installation/answer media attached and all five preexisting VMs verified unchanged. The initial parameter-conversion failure occurred before storage copying and was resolved by a guarded retry; its receipt is retained. This preparation issue did not involve application execution. Clean Server evidence applies only to that baseline; a fresh Windows 11 VM is not an added mandatory gate. See [the evaluation plan](PHASE1_SERVER_TEST_PLAN.md).

Published contents are source, tests, build/verification scripts, configuration/lockfiles, licenses/notices, curated documentation, sanitized host evidence and a synthetic dashboard preview. Historical intake files, caches, generated build outputs, operational configuration/sessions, captures and local ZIPs are excluded.

Current host evidence: Release build with zero warnings/errors; 41 core/storage/adapter checks, repeated with USB storage fixtures; all four executable gates from local and USB package folders including real-window/dispatcher/closure; 14 native workflow groups. Included runtime remains .NET/WPF 10.0.13. See [current host checks](PHASE1_WINDOWS_HOST_CHECKS.md), [current sanitized results](validation/PHASE1_WINDOWS_HOST_RESULTS.json), [acceptance evidence](PHASE1_ACCEPTANCE.md), [original results](validation/PHASE1_HOST_RESULTS.json) and [historical 36-check follow-up results](validation/PHASE1_FEEDBACK_RESULTS.json). Owner acceptance of the current dashboard/light styling is explicit; broader target-OS acceptance is not inferred.

The exact organization handle is Limited-Underground. Existing repositories and Trail Project #1 are outside this project's scope. Release publication, website deployment, live captures and device actions retain separate authorization requirements.

The owner-feedback follow-up adds qualified adapter suggestions and the File menu. The [feedback history](PHASE1_FEEDBACK.md) retains earlier failures; [current Windows host checks](PHASE1_WINDOWS_HOST_CHECKS.md) record subsequent verification. Implementation, interactive host checks and owner acceptance remain separate.



Historical feedback candidates exceeded the unchanged 60-second startup gate, and early native-helper approval/observation failures limited interactive checks. Subsequent testing passed all four local packaged executable gates and the named native workflows; those results do not erase earlier failures. The exact unchanged USB smoke failed while a concurrent copy ran, passed in 19.671 seconds during the separately approved brief hold, and failed again after resumption. Copy resumption and continued progress were independently verified. Copy-related USB contention is demonstrated; the underlying physical/filter/mapped-I/O mechanism is not fully isolated. After no Robocopy processes were present, a fresh extraction of the same immutable ZIP passed all four USB gates at 2026-10-15T17:28:48.2330088Z, including real-window startup in 2.3335344 seconds. No application workaround, deadline increase or package-format change was adopted. The same package has now passed four clean Server 2019 executable gates, while its interactive/evidence/cleanup gates remain pending. Issue #2 is complete for the accepted Phase 1 dashboard scope; #3 remains open pending the remaining clean-machine evidence. Phase 1 remains open and Phase 2 has not started. The owner separately accepted the current dashboard/light styling; app-control approval alone did not establish that acceptance.
