# Decision log

## Current reading route

D-001 through D-030 below are retained decisions in their original chronology.
Read [the current handoff](../CONTRIBUTING.md#current-handoff) and
[current architecture](ARCHITECTURE.md) before treating an old statement as
implemented scope or execution authority.

D-011's broader initial protocol proposal was followed by the bounded TCP-only
approval/implementation described in the [TCP contract](ARCHITECTURE.md#tcp-measurement-contract--overlay-only);
it does not approve the other engines. D-015 records visibility at creation,
not a live visibility query. D-024 through D-030 retain historical VM, cleanup,
reminder and background-work permissions; consumed grants and reminders do not
authorize present execution. Documentation maintenance continues under its named
scope while product development remains frozen. No technical decision ID is
renumbered or erased.

## Retained historical record


Direct owner instructions supersede earlier proposals and queued-state text in the preserved intake handoff.

Current visibility, October 25, 2026: the owner confirmed organization Project #2 should remain public. D-015 below records its private state at creation; it is preserved as history.

| ID | Decision | Status / authority |
|---|---|---|
| D-001 | Protocol Latency Analyzer, By Limited Underground; general-purpose open source | Decided by owner |
| D-002 | Windows-first WPF application; reusable core for future Linux application | Decided by owner in this chat |
| D-003 | Apache-2.0 application license | Decided by owner; does not license third-party components |
| D-004 | Begin Phase 1 portable application foundation | Decided by owner; later functional phases remain separate |
| D-005 | Windows 11 and Server 2019/2022/2025 targets; one Ethernet interface first | Decided by owner; application compatibility needs testing |
| D-006 | Portable self-contained ZIP and win-x64 development artifact | Implementation baseline; owner approved Server Desktop Experience baseline; Server Core is outside this GUI qualification |
| D-007 | .NET 10; custom lightweight MVVM; JSON configuration and SQLite through Microsoft.Data.Sqlite | Phase 1 implementation selections within approved architecture; resolved packages require license/version review |
| D-008 | Preserve approved dense dashboard layout | Decided by owner; mockup sample values/copy are not live or final |
| D-009 | Initial light styling | Owner accepted current light styling for Phase 1; no final official brand identity or future theme/default commitment |
| D-010 | Official brand assets, fonts, and palette | Pending owner input; do not describe provisional colors as verified brand identity |
| D-011 | First active protocol subset | Proposed ICMP/TCP/DNS/HTTP(S); pending before Phase 2 |
| D-012 | Native-first capture; optional existing Npcap | Architectural direction; exact backend needs per-OS proof |
| D-013 | Managed temporary Npcap install | Blocked by rights, ownership, cleanup/recovery validation and separate authorization |
| D-014 | Offline files, agents, combined correlation, additional adapters | Proposed extensions; not Phase 1 scope |
| D-015 | Separate GitHub repository and Project | Decided under separate owner setup authorization; public Limited-Underground/ProtocolLatencyAnalyzer and private organization Project #2 created; source publication remains separate |
| D-016 | macOS | No current commitment |
| D-017 | Publish Phase 1 source and reconcile Project completion/testing | Explicitly authorized by owner on October 15, 2026; source-only push, no release/website or elevated capability claim |
| D-018 | Clear adapter guidance and File menu | Owner feedback during Windows dashboard review; implement within Phase 1, retaining explicit selection and qualified connection/routing hints |
| D-019 | Finish Phase 1 Windows host checks before Phase 2 | Explicitly requested by owner; local and USB packaged startup and named workflows passed on the current host; preserve separate clean-machine, OS, branding and owner acceptance gates |
| D-020 | Retain flat self-contained package after bundling experiment | Diagnostic single-file bundle did not resolve the USB startup case and was not adopted; original application dependency lock contexts remain unchanged |
| D-021 | Guarded USB startup comparison during a brief hold of the identified copy | Explicit owner approval; hold lasted 22.6998139 seconds including settling, watchdog resumed successfully, same-copy progress independently verified. USB smoke failed/passed/failed with active/held/resumed copy; copy-related contention demonstrated, no application workaround adopted. Full USB gates were pending at that stage and subsequently passed under D-022; Phase 2 not started |
| D-022 | Repeat all four USB package gates once no concurrent copy is running | Explicit owner request; exact immutable ZIP passed all four unchanged 60-second gates on the current host at 2026-10-15T17:28:48.2330088Z. Update GitHub Project evidence before Phase 2; clean-machine, other-OS and owner acceptance remain separate |
| D-023 | Accept current dashboard and light styling for Phase 1 | Explicit owner acceptance; dashboard task #2 complete with the prior 14 native workflow groups. Official brand assets remain a separate future input |
| D-024 | Isolated Server evaluation qualification | Owner authorized official Microsoft trial downloads and isolated Server 2019/2022/2025 Desktop Experience VM tests, followed by deletion of only newly created evaluation VMs/artifacts. Inventory/protected identifiers and exact cleanup receipts required; see PHASE1_SERVER_TEST_PLAN.md |
| D-025 | Constrained evaluation guest and protected host state | Five preexisting VMs remain protected and were verified unchanged at guest readiness. One receipt-owned Server 2019 trial uses 3 GiB fixed RAM, 2 vCPUs, a 64 GiB dynamic disk and a disconnected Ethernet NIC. Its first successful guarded start recorded 4.70 GiB available. The owner manually restarted the trial and pressed a key after an initial UEFI DVD boot failure; installation progressed from the historical 21% checkpoint to the desktop. Standard Evaluation Desktop Experience 17763.3650 passed all four unchanged 60-second executable gates as a non-admin medium-integrity user, with no SDK/global runtime. Interactive workflows, evidence export and cleanup remain pending; see validation/PHASE1_SERVER2019_RESULTS.json. Each future creation/start still requires at least 4.5 GiB available RAM; the prior 3.7 GiB snapshot was a storage-preparation blocker. No authority to stop/start or delete preexisting VMs |
| D-026 | Keep preparing; test later | Historical owner deferral of VM creation, startup and qualification; official downloads/offline preparation continued. Superseded by the owner's explicit resume instruction in D-027 |
| D-027 | Resume bounded Phase 1 Server qualification | Owner resumed D-024 under the existing ownership/resource guards, subsequently directing internal-storage preparation in D-028 before further qualification. Preparation, guest startup, execution, acceptance and cleanup remain separate evidence layers; Phase 2 has not started |
| D-028 | Clean internal storage and relocate evaluation resources before continuing | Owner requested cleanup of the internal drives and use of internal SSD storage for evaluation media/VMs. The receipt-owned 2019 trial was Off during that completed preparation; the 2022 download remains paused with its partial preserved; 2025 has not started. Supported NuGet HTTP and npm cache cleanup removed 1,120,632,118 and 162,954,467 logical bytes respectively. A separate allowlisted cleanup removed 25,605,578,182 bytes of disposable build-download caches, retaining exact private cleanup receipts. Windows component cleanup completed with servicing result S_OK and no reboot; a separate reconciliation receipt resolves the incomplete wrapper receipt. Other free-space gains include the owner's independent moves. Media copy to internal NVMe completed with full source/destination SHA-256 verification and the original retained. VM relocation to internal SATA SSD completed with the trial Off at that historical checkpoint, internal installation/answer media attached and all five preexisting VMs verified unchanged. Fixed allowlisted roots and new relocation receipts preserve the original ownership history. An initial parameter-conversion failure before storage copying was resolved by a guarded retry and retained as preparation evidence. No download worker was active at that checkpoint. Subsequent Server 2019 desktop/executable evidence is recorded under D-025; interactive/evidence/cleanup gates remain pending |
| D-029 | Continue verified project-migration cleanup during available time | Owner requested ongoing follow-up for leftover project files after migration. The existing reminder checks every 15 minutes, skips competing work, and preserves unverified projects and owner data. This housekeeping is separate from application qualification and does not establish migration completeness or authorize deleting uncertain copies |
| D-030 | Pause screen control and continue background Phase 1 work | Owner requested that screen control remain paused until the desktop is released and authorized background Phase 1 work, including GitHub updates. This checkpoint performs evidence, documentation and tracker work only; no new GUI, UAC, VM lifecycle or download activity occurred. Preserve the four Server 2019 executable passes and partial GUI evidence without claiming full interactive acceptance, exported-content verification or cleanup |

Phase 1 does not authorize network/capture tests, driver installation, device changes, publication, or neighboring-project changes. Linux reuse is a design objective, not a claim that this Windows shell runs on Linux.

The isolated VM authorization permits the bounded evaluation work in D-024, including its scoped downloads and cleanup; it does not permit changing Hyper-V features, host networking, preexisting VMs/disks, or shared directories. Phase 1 remains open and Phase 2 has not started.

Server 2019 evidence follow-up under D-025/D-030: GUI review is paused by the owner after the four executable passes. The observer failed to detect a visibly usable application; exact task/process/session correlation and console observations support a cross-session limitation as an explanation, with the precise cause unproved. The observer-only receipt at 2026-10-16T01:36:27.6705874Z and all its original acceptance flags remain unchanged. The GUI-progress receipt at 2026-10-16T01:39:23.3620000Z links it and records seven passed narrow cases. Ctrl+S directory-picker and Ctrl+E export-dialog cancellations preserved state; Ctrl+N and Ctrl+O canceled only unsaved-changes warnings, leaving the native Open picker untested and zero whole checklist items claimed complete. Observed layout fit with scrolling is separate from reported 1024x768 display-adapter metadata; effective scaling remains unverified. The background checkpoint at 2026-10-16T02:25:14.1791161Z links the original receipts by hash and preserves later metadata-export UI completion, configuration save/load without an observed error, and the owner pause after Escape stopped further UI. Exported contents, configuration round-trip equivalence, full interactive acceptance, evidence export and cleanup remain pending. Earlier launcher failure and timeout receipts are preserved. An otherwise valid missing-adapter configuration should be accepted with the adapter unavailable/unselected, without substitution or a routing claim.
