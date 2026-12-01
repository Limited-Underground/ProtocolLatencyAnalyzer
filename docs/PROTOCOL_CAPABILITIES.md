# Protocol capability assessment

## Current reading route

The public foundation has no active protocol engine. The preserved, unpublished
preview implements **TCP connect over numeric IPv4 only**, with explicit Ethernet
adapter/address, explicit destination/port, one attempt and no retries. Its timeout
defaults to 3000 ms with 100–10000 ms bounds. Success reports monotonic connect
duration; failures report unavailable latency and classified outcomes. It is not
RTT, application response or physical-egress proof. See the authoritative
[TCP measurement contract](ARCHITECTURE.md#tcp-measurement-contract--overlay-only),
[lineage](validation/FOUNDATION_LINEAGE_20261102.json) and
[current handoff](../CONTRIBUTING.md#current-handoff).

The roster below predates the bounded TCP approval/implementation. Its “planned”
and “not approved” wording describes that assessment, not the present TCP overlay.
It does not authorize ICMP, DNS, HTTP/HTTPS, retries, scanning or UI expansion.

## Retained historical record


All protocol functions below are planned assessment scope, not Phase 1 implementation. Initial subset and specialized module order remain unapproved. Source-side use must not require an Analyzer destination agent, although useful responses require appropriate existing services.

| Protocol | Active candidate | Passive candidate / limitations | Cooperation | Proposed phase |
|---|---|---|---|---|
| ICMP | Echo RTT/nonresponse | Matched echo intervals/errors | Echo responder | 2/3 |
| TCP | Socket-connect duration | Observed handshake, reset, retransmission indicators | Listening service | 2/3 |
| UDP | Defined payload/response interval | Datagram metadata; semantic matching | Defined responder for RTT | 4 |
| DNS | Query-to-matched-response, fallback | Matched transactions; TCP framing | Resolver | 2/3 |
| HTTP/HTTPS | Headers/body completion, status; observable stages | Clear HTTP transactions; encrypted transport metadata | HTTP endpoint | 2/3 |
| TLS | Own handshake and certificate result | Available handshake metadata; encryption limits | TLS endpoint | 2, separate module later |
| SIP | OPTIONS/authorized transactions | Transaction/dialog matching, observable SDP | SIP service | 4 |
| RTP/RTCP | Defined stream/receiver reports | Clock-aware jitter, sequence observations, RTCP | Receiver for synthetic tests | 4 |
| HL7 MLLP | Framed message-to-correlated ACK | Reassembled framing and ACK matching | ACK-producing endpoint | 4 |
| HL7 FHIR | HTTP operations and response validation | HTTP visibility limits | Authorized FHIR endpoint | 4 |
| XML/SOAP | Request/response/fault matching | Observable framed envelopes | Compatible service | 4 |
| MQTT | Connection/QoS acknowledgments; defined request/reply | Control packets if visible | Broker; responder for request/reply | 4 |
| WebSocket | Upgrade, matched ping/pong or application reply | Clear frames; wss opacity | Responding endpoint | 4 |
| Custom TCP/UDP | Encoding/framing/payload/matching | Profile-defined semantics | Defined responder for turnaround | 4 |

Never combine unrelated measures into unexplained total latency. Probe nonresponse differs from proven network loss. Socket connect duration differs from captured SYN-to-SYN/ACK. HTTP reused connection stages are not zero-duration new handshakes. UDP send success does not establish round-trip time. HL7 ACK turnaround includes application processing; match MSH-10/MSA-2 within connection/session and distinguish ACK stages. RTP capture sequence gaps are not proven receiver loss. MQTT acknowledgment is not downstream business completion.

TCP needs bounded stream reassembly; packet boundaries are not application boundaries. Fragmentation, gaps, overlaps, truncation, drops and eviction must qualify results. Passive TLS does not reveal arbitrary application payloads; no interception/decryption is planned initially.

References: [TCP](https://www.rfc-editor.org/info/rfc9293/), [RTP/RTCP](https://www.rfc-editor.org/info/rfc3550/), [TLS 1.3](https://www.rfc-editor.org/info/rfc8446/), [SIP](https://www.rfc-editor.org/info/rfc3261/), [MQTT 5](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html), [WebSocket](https://www.rfc-editor.org/info/rfc6455/).

<a id="issue-5-proposal--october-28-2026--awaiting-owner-approval"></a>

## Issue #5 scope — October 28, 2026 — approved headless implementation

Authority: [issue #5, P2: Approve and implement initial active protocol subset](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer/issues/5), read back as open with Owner review required. The owner explicitly authorized the previously prepared TCP-only IPv4 eight-file implementation, deterministic tests and opt-in local loopback fixture. That current instruction supersedes the preparation-only approval gate in the historical handoff. Production/external-network tests, UI/persistence integration and issue closure remain outside this slice. Phase 1 acceptance remains open under its existing record.

### Subset and first implementation slice

Approved: **TCP connect only, IPv4, one explicitly requested endpoint** for the first useful active release. ICMP, DNS, HTTP/HTTPS, IPv6, profiles, repeated scheduling, reports and passive capture remain deferred under their existing task/phase boundaries. Deferral does not remove them from issue #5 or close the issue. Before this slice no protocol had an implemented or validated active path. Desktop rows remain Not implemented and displayed preview readings remain synthetic; the headless engine does not change that UI.

The first independently executable slice is the headless TCP request/result contract, source validation, socket adapter and focused tests. It returns one bounded in-memory result. It does not make the desktop capable of testing a target or constitute a usable active release by itself. Desktop controls and durable measurement/export behavior need a subsequent explicit implementation scope.

Reuse Core's `EthernetInterfaceInfo` stable ID/address metadata, Infrastructure's `EthernetInterfaceProvider` read-only inventory, the existing console test runner, locked build scripts and project reference graph. There is no existing protocol executor abstraction to reuse; introduce only the TCP-specific contracts needed for the injected socket and clock tests. Keep Core free of WPF/Windows APIs. Use the built-in socket/time APIs; add no dependency, package lock, project or solution change.

Existing `SessionDocument`, `SessionEvent`, `AnalyzerConfiguration`, JSON storage and SQLite schema remain unchanged. Generic session events are not a typed measurement store. This slice must not encode hidden measurement records in event messages, automatically save endpoints or change simulation provenance. Future UI/storage work can reuse the existing persistence guards and bounded sanitized summary events, with a separately defined typed measurement contract.

### Exact defaults and input bounds

| Setting | Approved contract |
|---|---|
| Start | Explicit caller invocation only; selecting an adapter, startup, loading a session or constructing the service sends nothing. |
| Destination | Unset by default. Exactly one canonical four-component dotted-decimal IPv4 literal; no hostname, URL, CIDR, range or endpoint list. Reject shortened, hex/octal, leading-zero forms, unspecified/0-net, multicast and reserved/class-E addresses, including limited broadcast. Loopback is allowed for an expressly selected fixture endpoint. |
| Destination port | Unset by default; explicit integer 1..65535. No inferred service port. |
| Source | Explicit selected stable adapter ID and one explicit IPv4 address. No implicit preferred adapter/address; bind that address with ephemeral local port 0. Production inventory must contain the same Up Ethernet adapter and source address immediately before socket creation. No fallback to Any or another adapter. |
| Connect timeout | 3000 ms default; integer 100..10000 ms. The deadline covers the connect call only, after validation/inventory/bind. It is not a total preflight or whole-operation deadline. |
| Attempts / retries | Exactly one attempt, zero application retries. No count/interval setting or scheduler in this slice. OS TCP retransmission behavior is not controlled or represented as extra application attempts. |
| Concurrency | At most one active operation per executor instance, including outstanding inventory and cleanup. Reject another request as Busy; do not queue it or create a second socket. |
| Payload / TLS / DNS | None. Establish and close the TCP connection; send no application payload, perform no DNS lookup or TLS handshake. |
| Persistence | One in-memory result; no automatic configuration/session writes or export. |

Validate request syntax and bounds before invoking inventory or creating a socket; pre-canceled valid requests also perform neither. For simultaneous invalid input and pre-cancellation, return InvalidRequest. Use a fresh read-only inventory through a small injectable callback wrapping the existing provider. Missing/down adapter, missing requested address or a bind address becoming unavailable is SourceUnavailable. Inventory failure is SourceInventoryUnavailable; neither substitutes a source.

Cancellation during inventory prevents any subsequent bind/connect, even if the OS query finishes later. Existing native inventory may not be cancellable: do not claim that canceling a wait stopped the OS query. Keep the busy guard until that query settles; observe its eventual completion and suppress all late transmission. A result may be selected before cleanup finishes, but operation completion/availability must not claim quiescence early. Do not add a general scheduler or permanent worker service to achieve this.

### Measurement, matching and result semantics

The metric is **socket-connect duration**: monotonic elapsed time immediately before the single `ConnectAsync` call through its observed completion. Exclude validation, inventory, binding, queueing, rendering and cleanup. Capture UTC start/end only as context; UTC clock changes must not alter elapsed duration. It is neither captured SYN-to-SYN/ACK RTT nor application response/service-health time.

One owned socket and one immutable operation ID associate completion with the exact requested numeric endpoint. Successful completion must include requested adapter/source/target, observed local IP/ephemeral port and remote IP/port, and source/remote equality checks. Snapshot endpoints before disposing the socket. Missing or contradictory required endpoint evidence cannot become a qualified Success; return InternalError with a fixed evidence-failure reason. On unsuccessful attempts, absent observed endpoints remain absent rather than copying requested values into observed fields.

Source-address binding and observed endpoints do not prove the physical egress interface, destination route or receipt by an application. Always retain `egress interface unverified` as the evidence qualification. No capture, interface reconfiguration or route inference is part of this slice.

Return separate nullable fields for successful connect duration and connect-attempt elapsed time. Only Success has a qualified connect-duration value; a refused/failed/timed-out/canceled attempt may have an attempt elapsed value if the connect call began. Preflight/Busy/invalid results have neither. Report no packet-loss percentage, aggregate percentile or zero-duration placeholder for missing measurements.

| Outcome | Classification |
|---|---|
| InvalidRequest / Busy | Request rejected before starting inventory/socket work, or executor already occupied. |
| SourceInventoryUnavailable / SourceUnavailable | Inventory failed, adapter/address invalid now, or bind reported AddressNotAvailable. |
| Success | Connect completed with matching observed endpoints before the application deadline and terminal cancellation selection. |
| Cancelled | Caller token observed at terminal-result selection; takes precedence over deadline/socket outcome at that selection. |
| TimedOut | Application connect deadline elapsed, or OS returned SocketError.TimedOut. Record application versus OS timeout origin. Nonresponse is not proof of packet loss. |
| ConnectionRefused | SocketError.ConnectionRefused; not an application-level service result. |
| NetworkUnreachable / HostUnreachable | Corresponding socket codes; do not infer cable failure or permanent target absence. |
| AccessDenied | SocketError.AccessDenied or an explicitly recognized security/access exception. |
| SocketError / InternalError | Other socket codes / unexpected non-socket failure; fixed diagnostic categories, no raw exception messages. Preserve a bounded numeric socket code where available. |

Freeze exactly one terminal result. At terminal selection: caller cancellation wins, otherwise application elapsed >= configured deadline wins, otherwise classify the observed socket completion. A success observed exactly at the deadline is TimedOut. Earlier OS timeout maps to TimedOut with OS origin. OperationAborted/Interrupted caused by our timeout/cancel maps to that selected outcome; an unrelated abort is SocketError. Late success cannot replace timeout/cancel or be recorded in another run.

The attempt owns its socket and must support abort/disposal plus observing eventual completion. Cancel/deadline requests close that socket. Retain the one-operation guard until inventory/socket completion and disposal actually settle; observe late faults, release once and permit a fresh socket only afterward. No raw exception text, targets or local addresses enter generic diagnostics; endpoint data stays in the deliberate in-memory result and private fixture evidence.

### Approved implementation file allowlist

Paths are repository-relative, rooted at the approved ProtocolLatencyAnalyzer checkout; they apply to the owner-approved isolated implementation worktree. Existing packaging changes remain in their own retained worktree.

| File | Permitted change |
|---|---|
| `src/ProtocolLatencyAnalyzer.Core/TcpConnectModels.cs` (new) | Bounded TCP request, immutable result/outcomes, endpoint evidence and minimal transport/attempt contracts. |
| `src/ProtocolLatencyAnalyzer.Infrastructure/TcpConnectProbe.cs` (new) | Validation, injected inventory and built-in TimeProvider use, one-operation guard, outcome selection and lifecycle ownership. |
| `src/ProtocolLatencyAnalyzer.Infrastructure/SocketTcpConnectTransport.cs` (new) | Owned IPv4 stream socket, explicit bind, cancellable connect, endpoint snapshot and disposal. |
| `tests/ProtocolLatencyAnalyzer.Tests/TcpConnectTests.cs` (new) | Fake inventory/socket/time fixtures, deterministic cases and explicitly opt-in disposable loopback fixture. |
| `tests/ProtocolLatencyAnalyzer.Tests/Program.cs` | Register focused tests and add `--tcp-loopback` without breaking existing default and `--storage-root` invocation/validation. |
| `docs/PROTOCOL_CAPABILITIES.md` | Record actual implemented/tested scope and limitations after approval. |
| `docs/PHASE1_ACCEPTANCE.md` | Update the owning cross-phase handoff without changing historical Phase 1 acceptance claims. |
| `README.md` | Document headless test reproduction and truthful availability; no new desktop capability claim. |

No other file is included. In particular: no Desktop, existing Core model, storage/schema, inventory provider, package/dependency, build/publish script or unrelated project edits. If implementation proves another file necessary, explain it and obtain a scope extension rather than quietly widening this list.

### Measurable acceptance and authorized fixtures

The owner approved the following deterministic and opt-in loopback boundary. Actual validation results are recorded in the implementation checkpoint below.

1. **No implicit traffic:** construction, invalid request, pre-cancellation and Busy create zero sockets; accepted invocation creates exactly one. No resolver, payload sender, default target/port, automatic retry or second concurrent connection exists.
2. **Input boundaries:** blank/hostname/URL/range/CIDR/IPv6/multicast/unspecified/reserved and ambiguous IPv4 syntax rejected; port 0/65536 and timeout 99/10001 rejected; ports 1/65535 and timeout 100/10000 accepted. Wrong/missing/down source, address ambiguity without explicit choice and disappearing bind address never fall back.
3. **Inventory lifecycle:** injected failure gives SourceInventoryUnavailable; cancel while inventory is pending prevents socket creation on eventual success/failure, observes faults and retains Busy until the pending query actually finishes.
4. **Deterministic timing:** built-in TimeProvider test subclass and controllable attempt completion prove success at a known 12 ms; preflight/bind delays excluded; UTC jumps irrelevant; success duration absent on every failure; attempt elapsed absent before connect. No external fake-time package or real sleeps needed.
5. **Deadline/cancel races:** synthetic completion just before/exactly at/after deadline; cancel before connect, during connect and simultaneous with timeout; earlier OS timeout; late completion cannot mutate result. Test the documented precedence and one-result rule.
6. **Outcome mapping:** inject refusal, network/host unreachable, access denied, address-not-available, OS timeout, unrelated abort, unknown socket error and unexpected failure. Assert exact status, timeout origin, bounded code and fixed diagnostic text. Do not generate these failures against outside hosts.
7. **Endpoint/resource evidence:** source and target equality, actual ephemeral port, absent failure endpoints, evidence read failure, socket disposal once, no unobserved late fault, Busy until quiescence, next explicit invocation uses a fresh socket. Cancellation must abort the owned socket, not only abandon a wait.
8. **Disposable loopback integration, opt-in only:** bind a test-owned listener to `127.0.0.1:0`, obtain that assigned port directly and pass only it to the socket transport. Use injected synthetic inventory advertising the fixture source, clearly marked as fixture provenance. Exercise successful connect, observed source/remote endpoints, closure and a subsequent fresh run. No port search, external DNS, firewall/adapter changes or non-loopback connection. Do not use a close-then-probe port race as deterministic refusal evidence. Listener and sockets are disposed in finally; a 15-second test watchdog detects hangs rather than asserting tight latency. Loopback proves socket mechanics, not real Ethernet routing, source inventory or all-OS compatibility.
9. **Regression/build gate after implementation:** run existing `scripts/Test.ps1` for a locked Release build and the 41 existing checks plus new deterministic cases, then invoke the new opt-in loopback mode from the same built runner. Preserve existing explicit storage-root behavior with a task-owned `.artifacts` fixture. Do not rerun accepted package/USB/GUI/Server matrices until an affected change or later integration warrants it.

Focused cases require independent review and saved commands/results/source hashes. Keep logs/fixtures under the isolated worktree's task-specific `.artifacts` area; preserve accepted artifacts and existing dirty work. Only the explicit opt-in loopback fixture is authorized here; no non-loopback network trial is implied.

### Approval and remaining release gates

The owner approved this TCP-only initial scope, defaults, eight-file allowlist and deterministic/loopback boundary and directed implementation without repeating approval. That approval does not grant desktop integration, schema changes, physical-network tests, publication, or closure of issue #5. Requirements review clarified timeout scope and actual resource quiescence before implementation.

Remaining gates: integrate the retained uncommitted engine slice through a separately authorized source-publication operation; separately scope explicit desktop start/cancel/results and measurement persistence/export; decide the later issue #5 protocols/defaults before implementing them; complete open Phase 1 Server interactive/evidence/cleanup and Server 2022/2025 qualification under their existing pause/resource rules; verify changed packaged behavior per claimed OS; finish dependency/notices/support evidence and owner acceptance; obtain separate release/publication authorization. No whole-product completion percentage is supported by the current unweighted roadmap.

Technical references supporting feasibility: [.NET Socket.ConnectAsync with cancellation](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.connectasync?view=net-10.0), [local endpoint binding](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.bind?view=net-10.0), [observed LocalEndPoint](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.localendpoint?view=net-10.0), [SocketError categories](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socketerror?view=net-10.0), [TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider?view=net-10.0), [owned socket disposal](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.dispose?view=net-10.0). These APIs do not establish application or operating-system acceptance.

### Implementation checkpoint — October 28, 2026

The approved headless slice is implemented in the exact eight-file allowlist above, based on source commit `5abeb7f67cb46a53263acdce25f86661b91213f0`. Four new source/test files plus the existing test runner and three owning documents changed. No existing Core/storage/inventory/Desktop/build script, package lock, dependency or solution/project file changed.

Actual results: canonical `scripts/Test.ps1` locked restore and Release solution build passed with 0 warnings / 0 errors; **41 foundation + 186 deterministic TCP checks passed**. A separate opt-in runner invocation with an explicit existing task-owned `--storage-root` and `--tcp-loopback` passed those suites and **8 loopback checks**, including two fresh operations, observed local/remote endpoints, no payload and client closure. These are 235 distinct checks; repeated suite executions are not additional coverage. The initial sandbox restore could not retrieve NuGet vulnerability metadata (NU1900); network-enabled locked restore and the final canonical script passed without disabling audit or changing dependencies. Initial diagnostic failures remain preserved.

Independent end-to-end source review found and corrected one defect: after successful connect, endpoint-read failures could otherwise be mislabeled as connection errors. The real transport now represents unavailable endpoint evidence explicitly, and the probe returns `InternalError / EndpointEvidenceUnavailable`. Deterministic tests require the fixed evidence diagnostic and no fabricated socket error code. The final independent review has no open actionable findings.

Timing starts at the connect/deadline boundary before invocation; synchronous connect setup cannot extend the original budget. Timeout/cancel selection is immutable before cleanup. `RunAsync` conservatively returns after actual inventory/socket/disposal completion; `CompletedUtc` records result selection, not a promise that cleanup completed at that instant. A noncancellable inventory query can therefore delay return. Cleanup exceptions yield a fixed nullable `CleanupDiagnostic = CleanupFailedExecutorUnavailable`, preserve the selected outcome and leave that executor Busy to avoid claiming safe reuse. Tests cover pending inventory/connect/disposal, late success/fault, exact deadline and simultaneous cancellation, and cleanup failures.

The original Phase 1 acceptance and remaining OS gates are unchanged. No real Ethernet source/routing, packet timing, external target, package, GUI, Server, production or release acceptance is claimed. Desktop/persistence follow-up and other protocols remain separate work under issue #5. No commit, merge, push, deployment or GitHub status update occurred. Private task evidence retains commands, logs, review transition table, patches and SHA-256 manifests; the base checkout and packaging worktree's preexisting changes remain preserved.
## TCP desktop integration — owner-approved eight-file slice — October 28, 2026

The owner explicitly approved using the existing TCP implementation worktree after STORAGE REVIEW verified checkpoint `20261028T173331Z-3fc31cdd` and released the write hold. That checkpoint covers the headless implementation and its evidence before these desktop edits; it does not cover the later desktop delta.

The exact desktop change allowlist is:

- `src/ProtocolLatencyAnalyzer.Desktop/DashboardViewModel.cs`
- `src/ProtocolLatencyAnalyzer.Desktop/MainWindow.xaml`
- `src/ProtocolLatencyAnalyzer.Desktop/MainWindow.xaml.cs`
- `src/ProtocolLatencyAnalyzer.Desktop/App.xaml.cs`
- `src/ProtocolLatencyAnalyzer.Desktop/TcpDesktopTests.cs` (new)
- `README.md`
- `docs/PROTOCOL_CAPABILITIES.md`
- `docs/PHASE1_ACCEPTANCE.md`

The Active Tests panel reuses stable Ethernet IDs and structured address metadata. Source IPv4 must be chosen explicitly; target/port begin blank; timeout remains 3000 ms within 100..10000. One persistent executor serves the window. TCP ownership is separate from storage busy state so Cancel remains enabled. Inputs/Refresh/conflicting session/file/configuration actions are guarded; navigation remains usable. Demo mode never starts real execution.

UI cancellation suppresses a late successful result, even if an executor selected success before cancellation but returned after cleanup. Context generation, session ID and closed-state checks reject stale completions. First close during a run requests cancellation and defers closure; after cleanup the user can close again through the existing unsaved-session flow. Inventory timeout never claims OS-query termination or silently enables overlapping starts. Success alone displays connect duration; failures display unavailable latency and fixed outcome classification, with observed endpoint/egress qualifications. Cleanup failure prevents executor replacement/reuse.

Storage/schema/Core/Infrastructure/console-test-project files are unchanged by this desktop slice. Session/configuration/export serialization remains equivalent; tests compare the actual window session/configuration/export snapshots and dirty state before and after a measurement. Results/targets/source-address/timeout choices are not saved or converted into session events. No measurement persistence/export, additional protocol, driver operation, server change, publication or external scanning occurred.

Validation passed: canonical locked Release build 0 warnings/errors; 41 existing foundation and 186 existing TCP deterministic checks; 86 new view-model/actual-WPF-control checks; affected `--smoke-check` model/demo/layout mode exit 0. UI cases cover inputs/bounds, explicit source/no fallback, Start/Cancel/overlap, cancellation/late success, source/session/closed generations, cleanup failure, navigation, file guards, bindings, two viewport sizes and unchanged persistence snapshots. The 1536x1024 render was inspected visually. All new UI tests are offline, with synthetic inventory/executor, and do not establish physical Ethernet or external-target behavior. The previously accepted eight loopback engine checks were not rerun because the executor source did not change.

Independent lifecycle/code/test review found and corrected late-success-after-cancel/close handling and misleading status text; final review has no open material findings. The desktop remains a development-build candidate. Portable-package validation for the changed UI, target-OS interactive/evidence gates, real authorized Ethernet qualification and owner release acceptance remain separate. No completion percentage or issue closure is inferred.
