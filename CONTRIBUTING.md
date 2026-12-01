# Contributing and resuming Protocol Latency Analyzer

## Current handoff

**November 3, 2026: product development remains frozen indefinitely.** The owner
clarified that the freeze does not stop authorized documentation maintenance.
Preservation, recovery tooling and isolated validation still require their named
scope and prerequisites. Historical feature approvals and physical grants do not
resume product work. This handoff grants no build, app launch, network target trial,
VM lifecycle, installation, release or deployment operation.

This portable reading path requires no chat history, private skill or model memory:

| Reading need | Maintained route | Scope |
|---|---|---|
| Purpose and source profiles | [README](README.md) | Public foundation versus unpublished TCP preview |
| Architecture and interfaces | [Architecture](docs/ARCHITECTURE.md) | Twelve arc42 sections; TCP contract, storage and platform boundaries |
| Requirements and release gates | [Phase 1 acceptance](docs/PHASE1_ACCEPTANCE.md), [protocol scope](docs/PROTOCOL_CAPABILITIES.md) | Original criteria retained; later TCP evidence identified separately |
| Security and privacy | [Architecture risks](docs/ARCHITECTURE.md#11-risks-and-technical-debt), [data rules below](#data-security-and-housekeeping), [risk register](docs/RISK_REGISTER.md) | Explicit targets/data, bounded diagnostics and unresolved gaps |
| Testing and compatibility | [Build and recovery](docs/BUILD_AND_RECOVERY.md#locked-build-and-focused-verification), [compatibility](docs/COMPATIBILITY_MATRIX.md) | Historical checks are evidence, not current execution permission |
| Recovery and reproducibility | [Qualified reconstruction](docs/BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026) | Declared current-host source publish; separate binary/runtime claims |
| Status and next action | This handoff and [Project #2](https://github.com/orgs/Limited-Underground/projects/2) | Repository owns facts; Project owns live tasks/dependencies |
| Decisions and dependencies | [Decisions](docs/DECISION_LOG.md), [dependencies](docs/DEPENDENCIES.md) | Dated rationale, locked inputs and supplier limits |
| Historical proposals | [Phase 0](docs/PHASE0_ASSESSMENT.md), [proposal](docs/ARCHITECTURE_PROPOSAL.md), [roadmap](docs/ROADMAP.md), [capture research](docs/CAPTURE_ENGINE_RESEARCH.md) | Intended scope, not implemented features or current authority |

### Source, evidence and limits

The documentation topic starts from public main
`3c8367f3d4a6780061046c551df0d4a6f40e8447`; application source is unchanged from
`5abeb7f67cb46a53263acdce25f86661b91213f0`. TCP executor/desktop and packaging
fixes remain a separately preserved **uncommitted overlay**, not merged code.
A plain public-main checkout has the desktop foundation, not the TCP preview.
The [lineage manifest](docs/validation/FOUNDATION_LINEAGE_20261102.json) pins the
overlay, retained patches and exact accepted ZIP. This documentation does not
integrate that source or change the immutable package.

Retained implementation evidence records 41 foundation, 186 deterministic TCP and
86 actual WPF-control checks. Eight real loopback assertions are separate.
November 1 Server 2019 qualification passed five executable gates and all 439
package-file hashes; its [dated result](docs/validation/TCP_PREVIEW_SERVER2019_20261101.json)
remains **PARTIALLY QUALIFIED — SPECIFIC GAPS**. These are historical counts,
not tests executed by this documentation task. Earlier Phase 1 visual approval is
not TCP preview release approval or a new standard-user qualification.

The November 2 [independently reviewed source reconstruction](docs/BUILD_AND_RECOVERY.md#qualified-current-host-source-reconstruction-on-november-2-2026)
is a **QUALIFIED PASS** for the declared isolated current-host source publish and
package. It used the sealed 67-file snapshot and cold package caches. Of 439 ZIP
members, 431 matched the accepted preview and eight differed; full binary causality
and IL equivalence remain unproved. The total 1,438.153 seconds exceeded the
15-minute plan; 61.15 seconds describes only the successful publish. Packaged
runtime metadata does not demonstrate an executed runtime. No clean-machine,
hermetic-toolchain, data restoration or new OS acceptance follows.

Open release boundaries include SQLite error 14 on longer paths (failure stage
and exact cutoff unresolved), non-admin native workflows, operator acceptance,
actual Ethernet/source behavior, realistic network timeout/cancellation and
Server 2022/2025 qualification. No defensible whole-product percentage is available.
Product correction and execution remain frozen unless separately authorized.

### Next safe action and ownership

The existing PLA owner maintains product facts. The foundation coordinator owns
common standards, portfolio/freeze tracking and handbook assembly. Current work is
local documentation reconciliation. Freeze the exact delta and evidence for the
coordinator's allocated fresh-reader review, then wait for its explicit publication
release. Do not self-assign another reviewer or execution slot.

PR #13 is existing dated review history, not a standing publication grant or an
assertion of live PR state. This maintenance task permits no remote query, commit,
push, PR change, merge or release. Earlier permission for a specific documentation
commit does not publish later edits automatically. Separate authorization must name
the exact reviewed delta and operation. A resource slot alone grants no product,
network, VM lifecycle or release authority.

## Working rules

If it is not on the task list, do not touch it. Verify repository, branch/ref,
remotes, dirty files and active file owners before writing. Preserve source,
accepted artifacts, history and failures without reset, stash, clean, forced push
or broad cleanup. Use an isolated topic when canonical source is dirty; never
silently integrate historical overlays. Read scripts before authorized execution.

Use focused checks and reuse unchanged evidence at its original scope. Separate
intended, implemented, demonstrated and unresolved claims. For documentation-only
changes run `python scripts/Check-Documentation.py --self-test` from this root;
it checks local links/anchors, reading routes and demonstrated stale-claim risks
without product execution or external access. Do not run product tests for prose.
The [build guide](docs/BUILD_AND_RECOVERY.md) describes separately gated procedures.

Preserve dated acceptance/decision records. Update current claims and their route
when facts change, retaining evidence identity, limits, blocker and next owner/action.
Skills and AI assistants are optional aids; neither a skill nor a model replaces
repository instructions or grants authority. No proprietary AI tool is required
for the documented source or documentation checks.

## Data, security and housekeeping

Core remains independent of WPF; Desktop owns presentation/dialogs;
Infrastructure owns persistence and OS adapters. Session metadata export is not a
database backup. TCP targets/results are neither persisted nor exported. Failures
show unavailable latency; do not fabricate zero milliseconds or silently relocate
failed storage. Use only synthetic data for isolated validation.

Keep interface identifiers, sessions, credentials, guest disks and raw recovery
material out of public Git and handbook search inputs. Report sensitive findings
through the existing owner-approved private channel with a minimal redacted
reproducer; do not post secrets in an issue. A public vulnerability-reporting
service/address has not been established by this task.

No cleanup is part of this candidate. Canonical dirty work, worktrees, packages,
failed attempts and recovery disks remain preserved. Ordinary-source custody was
verified on a separate internal disk; private credentials/live VM state are excluded.
It is not off-laptop protection or demonstrated runtime recovery. New reconstruction
and documentation outputs remain C-local unless separately checkpointed; no new
backup is claimed. Private custody paths/receipts stay in project-control records.
