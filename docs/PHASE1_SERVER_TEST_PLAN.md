# Phase 1 isolated Server evaluation plan

## Current reading route

This is a retained foundation-era isolated-evaluation plan and its dated resource,
media and VM records. Old download, start, shutdown, deletion, cleanup and
reminder approvals are historical/consumed; none is current VM or network authority.
No evaluation lifetime, present resources or VM state is inferred from these
snapshots. No VM operation or media download occurred in this documentation task.

Use [current compatibility](COMPATIBILITY_MATRIX.md) and
[the November 1 TCP result](validation/TCP_PREVIEW_SERVER2019_20261101.json) for
later, partial Server 2019 qualification of the private overlay. That different
guest's Administrator context does not inherit the older standard-user result.
Server 2022/2025 TCP qualification remains open. The
[current handoff](../CONTRIBUTING.md#current-handoff) owns execution boundaries;
the [qualified source rebuild](BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026)
adds no VM/runtime acceptance.

## Retained historical record


The owner authorized official Microsoft trial-image downloads, isolated Windows Server 2019/2022/2025 Desktop Experience VM qualification, and deletion of only newly created project evaluation resources afterward. Phase 1 remains open; Phase 2 has not started. The current dashboard and light styling are owner-accepted for Phase 1, without a final official brand-identity or future theme commitment.

## Current checkpoint and prerequisites

The owner authorized isolated Windows Server 2019, 2022 and 2025 Desktop
Experience qualification using official evaluation images. The Server 2019
trial reached the desktop, and the unchanged self-contained application
package passed smoke, storage, render and real-window/dispatcher/closure as a
standard user within the existing 60-second deadlines. The installed x64
baseline is build 17763.3650, with image-provided KB5020627, KB5019966 and
KB5020374; no updates, SDK or separate .NET runtime were installed.

Narrow UI observations include canceled Save/Export dialogs and unsaved-change
warnings, synthetic-session operations and configuration save/load without an
observed error. Native Open-picker cancellation, exported-content inspection,
full configuration round-trip and other listed workflows remain unverified.
A noninteractive observer failed to see a window in the standard user's other
session; cross-session observation is a supported explanation, not a proved
cause. Keep the original failure evidence. None of the eight interactive
checklist items is claimed fully complete. Evidence export and cleanup remain
incomplete. Screen and VM work are paused until the owner releases them.

Server 2022 and 2025 evaluation media have local length and SHA-256 receipts,
but no published vendor digest was compared. Download and custody do not
qualify either OS. Installation, execution, interactive acceptance and cleanup
remain pending. The Server 2019 evaluation baseline is not a current patched
or activated production baseline. Windows 11 host evidence is separate; a
fresh Windows 11 VM is not an added mandatory Phase 1 gate.

For any resumed guest operation, first confirm current authorization, exact
receipt-owned resources and available capacity. Run one guest at a time with
2 vCPUs, 3 GiB fixed RAM, one 64 GiB dynamic disk, Generation 2, the Microsoft
Windows Secure Boot template, automatic checkpoints disabled and one
disconnected Ethernet NIC. Require at least 4.5 GiB free host RAM before each
creation or start. Do not alter preexisting VMs, host networking or protected
owner applications to satisfy the guard. A resource shortfall is a preparation
blocker, not an application test failure.

## Inventory and ownership controls

Before any evaluation resource mutation, inventory preexisting VM identities,
attached disks and resolved storage paths, and retain that protected inventory
privately. Use fixed, explicitly allowlisted evaluation roots with a dedicated
child directory per OS or run. Resolve every path and refuse collisions,
reparse-point escapes or targets outside those roots. Verify the target and
its attached disks and media belong exclusively to this evaluation; never
relocate a live disk with generic file operations. Preserve original and later
relocation receipts without rewriting ownership history. Keep exact resource
identifiers, paths, hashes and cleanup receipts private.

Transfer only the immutable self-contained package and synthetic fixtures into
the offline guest. Do not install an SDK or separate .NET runtime, and do not
import owner sessions, captures or credentials. Uncertain ownership, path
identity or restore state stops mutation and cleanup.

## Four qualification gates per operating system

| Gate | Required evidence | Pass condition |
|---|---|---|
| 1. Image and clean OS baseline | Official Microsoft source/final URL, downloaded bytes and SHA-256, ISO edition/language/build, installed Desktop Experience edition/build, architecture, patch inventory, evaluation/activation state, clock, CPU/RAM/disk configuration | Clean x64 installation reaches the desktop; exact baseline recorded; no SDK/separate runtime added |
| 2. Immutable package validation | ZIP hash, extraction result, packaged smoke/storage/render modes and actual window/dispatcher/closure check, exit codes and timings | All four existing executable gates pass with their unchanged 60-second deadlines; actual launch is observed and errors retained |
| 3. Standard-user interactive workflows | Standard-user/elevation state and sanitized results for the checklist below | Named workflows pass as standard user without installing a runtime, sending traffic, capturing, or elevating the application |
| 4. Evidence and cleanup | Private raw receipts, sanitized summary, failure details, exact owned-resource cleanup receipt and protected-inventory comparison | Results distinguish passes/failures/untested; only receipt-owned VM/artifacts removed; existing resources unchanged |

Offline evaluation guests are not assumed patched or activated. Record their actual state; do not describe an unpatched evaluation image as a current production baseline. Any later update/network/activation requirement needs a bounded plan, since this plan does not attach guests to a network or provide credentials.

## Standard-user interactive checklist

1. Launch the extracted executable, observe an empty initial state, identity, readable layout, and unavailable capture/protocol actions. Record actual display resolution/scaling.
2. Inspect File menu and Ctrl+N/O/S/E while the session-name field has focus; cancel dialogs and verify state remains intact.
3. Toggle demonstration data and verify its label; save/export excludes synthetic measurements. No active tests or capture can start.
4. Rename/save/new/open a synthetic session; verify metadata and selection restoration. A disconnected guest may have no Ethernet inventory: verify truthful empty/unavailable state instead of requiring a physical interface or changing networking.
5. Save/load configuration; reject invalid and future-version fixtures safely. Accept an otherwise valid configuration referencing an unavailable adapter, leave it unavailable/unselected without substituting another adapter, and make no routing claim.
6. Export session metadata; check expected fields and absence of secrets, payloads, and synthetic measurements.
7. Test a project-owned read-only destination and malformed session. Distinguish an operating-system dialog refusal from an application write failure; verify previous valid state survives. Do not change host security/ACL settings.
8. Edit the synthetic session, close/Cancel, verify retention, then discard only that test session and reopen. Verify clean shutdown and no acquisition resume.

Retain all failures, deadlines and environment limitations; do not lengthen deadlines to create a pass. A failed capture/protocol action is not part of Phase 1 because those capabilities are not implemented. Do not infer their compatibility from foundation checks.

## Cleanup and reporting

Export evidence before cleanup. Resolve and verify every cleanup target remains beneath its fixed receipt-owned evaluation root; match each VM by its exact creation-receipt ID and any verified relocation receipt, and confirm attached disks are exclusively owned by it. Remove only that VM and its allowlisted disks/media/test artifacts after use. Never delete preexisting VMs/disks, shared directories, owner data, or artifacts with uncertain ownership. If ownership or deletion is uncertain, stop cleanup and report retained resources rather than broadening deletion. Preserve evidence and cleanup receipts outside the disposable per-VM directories. Public results include OS/edition/build/patch/evaluation baseline, package hash, standard-user status, gate timings/outcomes, unresolved limitations, and cleanup confirmation without private paths/VM IDs/credentials. Download, installation, test execution, acceptance, and deletion are separate states. Keep issue #3 clean-machine qualification pending until relevant evidence exists; issue #4 can show evaluation preparation In Progress with OS results still Needs Testing. A fresh Server installation establishes clean-machine evidence for that Server baseline only. Fresh Windows 11 VM coverage is unestablished, not an added mandatory gate: current Windows 11 host evidence remains valid. Bounded Phase 1 acceptance may combine that evidence with qualified clean Servers; broader Windows releases and production configurations remain distinct.
