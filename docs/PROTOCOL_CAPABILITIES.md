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

## Issue #5 proposal — October 28, 2026 — awaiting owner approval

Authority: [issue #5, P2: Approve and implement initial active protocol subset](https://github.com/Limited-Underground/ProtocolLatencyAnalyzer/issues/5), read back as open with Owner review required. The owner authorized requirements/preparation only in this task. This section is a proposal, not an approved change to D-011 or permission to send traffic. No production implementation or network tests have occurred. Phase 1 acceptance remains open under its existing record.

### Subset and first implementation slice

Recommend **TCP connect only, IPv4, one explicitly requested endpoint** for the first useful active release. ICMP, DNS, HTTP/HTTPS, IPv6, profiles, repeated scheduling, reports and passive capture remain deferred under their existing task/phase boundaries. Deferral does not remove them from issue #5 or close the issue. No protocol currently has an implemented or validated active path: dashboard rows say Not implemented, and sample readings are synthetic.

The first independently executable slice is the headless TCP request/result contract, source validation, socket adapter and focused tests. It returns one bounded in-memory result. It does not make the desktop capable of testing a target or constitute a usable active release by itself. Desktop controls and durable measurement/export behavior need a subsequent explicit implementation scope.

Reuse Core's `EthernetInterfaceInfo` stable ID/address metadata, Infrastructure's `EthernetInterfaceProvider` read-only inventory, the existing console test runner, locked build scripts and project reference graph. There is no existing protocol executor abstraction to reuse; introduce only the TCP-specific contracts needed for the injected socket and clock tests. Keep Core free of WPF/Windows APIs. Use the built-in socket/time APIs; add no dependency, package lock, project or solution change.

Existing `SessionDocument`, `SessionEvent`, `AnalyzerConfiguration`, JSON storage and SQLite schema remain unchanged. Generic session events are not a typed measurement store. This slice must not encode hidden measurement records in event messages, automatically save endpoints or change simulation provenance. Future UI/storage work can reuse the existing persistence guards and bounded sanitized summary events, with a separately defined typed measurement contract.

### Exact defaults and input bounds

| Setting | Proposed contract |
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

### Future implementation file allowlist

Paths are repository-relative, rooted at the approved ProtocolLatencyAnalyzer checkout; they apply only after explicit owner approval and in a new isolated task worktree. Existing packaging changes remain in their own retained worktree.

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

### Measurable acceptance and authorized-fixture proposal

The following tests are proposed for the implementation approval, not executed by this preparation task.

1. **No implicit traffic:** construction, invalid request, pre-cancellation and Busy create zero sockets; accepted invocation creates exactly one. No resolver, payload sender, default target/port, automatic retry or second concurrent connection exists.
2. **Input boundaries:** blank/hostname/URL/range/CIDR/IPv6/multicast/unspecified/reserved and ambiguous IPv4 syntax rejected; port 0/65536 and timeout 99/10001 rejected; ports 1/65535 and timeout 100/10000 accepted. Wrong/missing/down source, address ambiguity without explicit choice and disappearing bind address never fall back.
3. **Inventory lifecycle:** injected failure gives SourceInventoryUnavailable; cancel while inventory is pending prevents socket creation on eventual success/failure, observes faults and retains Busy until the pending query actually finishes.
4. **Deterministic timing:** built-in TimeProvider test subclass and controllable attempt completion prove success at a known 12 ms; preflight/bind delays excluded; UTC jumps irrelevant; success duration absent on every failure; attempt elapsed absent before connect. No external fake-time package or real sleeps needed.
5. **Deadline/cancel races:** synthetic completion just before/exactly at/after deadline; cancel before connect, during connect and simultaneous with timeout; earlier OS timeout; late completion cannot mutate result. Test the documented precedence and one-result rule.
6. **Outcome mapping:** inject refusal, network/host unreachable, access denied, address-not-available, OS timeout, unrelated abort, unknown socket error and unexpected failure. Assert exact status, timeout origin, bounded code and fixed diagnostic text. Do not generate these failures against outside hosts.
7. **Endpoint/resource evidence:** source and target equality, actual ephemeral port, absent failure endpoints, evidence read failure, socket disposal once, no unobserved late fault, Busy until quiescence, next explicit invocation uses a fresh socket. Cancellation must abort the owned socket, not only abandon a wait.
8. **Disposable loopback integration, opt-in only:** bind a test-owned listener to `127.0.0.1:0`, obtain that assigned port directly and pass only it to the socket transport. Use injected synthetic inventory advertising the fixture source, clearly marked as fixture provenance. Exercise successful connect, observed source/remote endpoints, closure and a subsequent fresh run. No port search, external DNS, firewall/adapter changes or non-loopback connection. Do not use a close-then-probe port race as deterministic refusal evidence. Listener and sockets are disposed in finally; a 15-second test watchdog detects hangs rather than asserting tight latency. Loopback proves socket mechanics, not real Ethernet routing, source inventory or all-OS compatibility.
9. **Regression/build gate after implementation:** run existing `scripts/Test.ps1` for a locked Release build and the 41 existing checks plus new deterministic cases, then invoke the new opt-in loopback mode from the same built runner. Preserve existing explicit storage-root behavior with a task-owned `.artifacts` fixture. Do not rerun accepted package/USB/GUI/Server matrices until an affected change or later integration warrants it.

Focused cases require independent review and saved commands/results/source hashes. Keep logs/fixtures under the isolated worktree's task-specific `.artifacts` area; preserve accepted artifacts and existing dirty work. No network fixture authority is implied until the owner approves this proposal, including the loopback boundary.

### Approval and remaining release gates

Independent requirements review found this slice READY for approval, with timeout scope and actual resource quiescence clarified above. **Production implementation is BLOCKED pending owner approval** of TCP-only initial scope, these defaults, file allowlist and deterministic/loopback test boundary. Approval does not grant desktop integration, schema changes, physical-network tests, publication, or closure of issue #5.

Remaining gates: implement/review the approved engine slice; separately scope explicit desktop start/cancel/results and measurement persistence/export; decide the later issue #5 protocols/defaults before implementing them; complete open Phase 1 Server interactive/evidence/cleanup and Server 2022/2025 qualification under their existing pause/resource rules; verify changed packaged behavior per claimed OS; finish dependency/notices/support evidence and owner acceptance; obtain separate release/publication authorization. No whole-product completion percentage is supported by the current unweighted roadmap.

Technical references supporting feasibility: [.NET Socket.ConnectAsync with cancellation](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.connectasync?view=net-10.0), [local endpoint binding](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.bind?view=net-10.0), [observed LocalEndPoint](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.localendpoint?view=net-10.0), [SocketError categories](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socketerror?view=net-10.0), [TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider?view=net-10.0), [owned socket disposal](https://learn.microsoft.com/en-us/dotnet/api/system.net.sockets.socket.dispose?view=net-10.0). These APIs do not establish application or operating-system acceptance.
