# Protocol Latency Analyzer contributor adapter

Read [README](README.md), then [the current handoff and working rules](CONTRIBUTING.md)
before changing anything. They hold the source state, task scope and limits for
human and automated contributors.

On the maintainer's PC this repository sits in the Limited Underground workspace. Its rules file, `AGENTS.md` at the workspace root, comes first, including the device register; where this file disagrees, the workspace file wins and this file should be corrected.

Since December 1, 2026 there is one source: `main` includes the TCP connect
preview. New product features are parked; work that needs no hardware
(documentation, tests, fixes) may proceed. Work on a topic branch and open a pull
request; the owner merges. Network trials against real targets, VM work, releases
and deployments need the owner's go-ahead each time.

Checks: `python scripts/Check-Documentation.py --self-test` for documentation;
`scripts/Test.ps1` for code changes. No skill, private tool or AI assistant is
required.
