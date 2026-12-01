#!/usr/bin/env python3
"""Offline checks for PLA's maintained documentation; no product execution."""
import argparse
import os
import re
import sys
from collections import Counter
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[1]
HISTORY = "## Retained historical record"
HISTORICAL_DOCS = {
    "README.md", "docs/ARCHITECTURE_PROPOSAL.md",
    "docs/CAPTURE_ENGINE_RESEARCH.md", "docs/COMPATIBILITY_MATRIX.md",
    "docs/DECISION_LOG.md", "docs/DEPENDENCIES.md", "docs/GITHUB_SETUP.md",
    "docs/PHASE1_ACCEPTANCE.md", "docs/PHASE1_FEEDBACK.md",
    "docs/PHASE1_SERVER_TEST_PLAN.md", "docs/PHASE1_WINDOWS_HOST_CHECKS.md",
    "docs/PROGRESS_LOG.md", "docs/PROTOCOL_CAPABILITIES.md",
    "docs/RISK_REGISTER.md", "docs/ROADMAP.md",
}
LINK = re.compile(r"!?\[[^\]\n]*\]\(([^\s)]+)(?:\s+\"[^\"]*\")?\)")
FENCE = re.compile(r"(?ms)^(`{3,}|~{3,})[^\n]*\n.*?^\1\s*$")
STALE = [
    r"\bno new clean (?:source )?build under this task\b",
    r"\bsource (?:build|rebuild|reconstruction) (?:is|remains) "
    r"(?:unproved|unproven|prospective|never run)\b",
    r"\bTCP (?:executor|desktop integration|implementation|subset) "
    r"(?:is |remains )?(?:only planned|not implemented|unapproved)\b",
    r"\bowner foundation brief permits\b.*\btopic commits\b",
]
PRIVATE = re.compile(
    r"\b[A-Za-z]:[\\/]|-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----|"
    r"\b(?:github_pat_|gh[pousr]_|sk-proj-)[A-Za-z0-9_-]{20,}"
)


def without_code(text):
    return FENCE.sub("", text)


def current_text(text):
    text = text.split(HISTORY, 1)[0]
    # The build guide keeps an explicitly superseded table as recovery history.
    text = re.sub(
        r"(?ms)^#### Historical pre-reconstruction checkpoint\n.*?(?=^## |\Z)",
        "", text,
    )
    return without_code(text)


def claim_errors(text):
    prose = " ".join(current_text(text).split())
    errors = ["stale current claim: " + rule for rule in STALE
              if re.search(rule, prose, re.I)]
    if PRIVATE.search(current_text(text)):
        errors.append("private absolute path or secret marker in current prose")
    return errors


def anchors(text):
    seen = Counter()
    result = set(re.findall(r'<a\s+(?:id|name)=["\']([^"\']+)', text))
    for heading in re.findall(r"(?m)^#{1,6}\s+(.+?)\s*#*\s*$", without_code(text)):
        slug = re.sub(r"[^\w\- ]", "", heading.lower()).replace(" ", "-")
        count = seen[slug]
        seen[slug] += 1
        result.add(slug if not count else f"{slug}-{count}")
    return result


def link_error(source, target, contents):
    url = urlsplit(target)
    if url.scheme or url.netloc:
        return None  # Offline: never claim remote reachability.
    path = unquote(url.path)
    resolved = Path(os.path.abspath(source.parent / path)) if path else source
    if not resolved.resolve().is_relative_to(ROOT.resolve()):
        return "local link escapes repository: " + target
    relative = resolved.relative_to(ROOT)
    cursor = ROOT
    for part in relative.parts:
        names = {p.name for p in cursor.iterdir()} if cursor.is_dir() else set()
        if part not in names:
            return "missing or wrong-case local link: " + target
        cursor /= part
    if not resolved.is_file():
        return "local link is not a file: " + target
    if url.fragment and resolved.suffix.lower() == ".md":
        text = contents.get(resolved)
        if text is None:
            text = resolved.read_text(encoding="utf-8")
        if unquote(url.fragment) not in anchors(text):
            return "missing local anchor: " + target
    return None


def check_documents():
    paths = [ROOT / name for name in ("README.md", "CONTRIBUTING.md", "AGENTS.md")]
    paths += sorted((ROOT / "docs").glob("*.md"))
    contents = {p: p.read_text(encoding="utf-8") for p in paths}
    errors = []
    link_count = 0
    for path, text in contents.items():
        name = path.relative_to(ROOT).as_posix()
        if name in HISTORICAL_DOCS and HISTORY not in text:
            errors.append(name + ": historical scope boundary missing")
        if name != "docs/PHASE0_ASSESSMENT.md":  # Explicitly dated assessment.
            errors += [name + ": " + error for error in claim_errors(text)]
        for match in LINK.finditer(without_code(text)):
            link_count += 1
            error = link_error(path, match[1], contents)
            if error:
                errors.append(name + ": " + error)
    handoff = contents[ROOT / "CONTRIBUTING.md"]
    for target in ("README.md", "docs/ARCHITECTURE.md", "docs/BUILD_AND_RECOVERY.md",
                   "docs/PHASE1_ACCEPTANCE.md", "docs/PROTOCOL_CAPABILITIES.md",
                   "docs/COMPATIBILITY_MATRIX.md", "docs/DECISION_LOG.md",
                   "docs/DEPENDENCIES.md"):
        if target not in handoff:
            errors.append("CONTRIBUTING.md: required reading route missing: " + target)
    architecture = contents[ROOT / "docs/ARCHITECTURE.md"]
    sections = re.findall(r"(?m)^## (\d+)\. ", architecture)
    if sections != [str(i) for i in range(1, 13)]:
        errors.append("ARCHITECTURE.md: twelve ordered arc42 sections required")
    print(f"Checked {len(contents)} Markdown files and {link_count} links (offline).")
    return errors


def self_test():
    """Negative cases reproduce the stale-claim, case/anchor and privacy risks."""
    cases = 0
    for text in (
        "No new clean build under this task; heavy slot held elsewhere.",
        "Source reconstruction remains prospective.",
        "TCP implementation is only planned.",
        "Owner foundation brief permits reviewed topic commits.",
        "Private evidence at C:" + chr(92) + "Users" + chr(92) + "owner.",
        "-----BEGIN PRIVATE KEY-----",
        "github_pat_" + "x" * 25,
    ):
        if not claim_errors(text):
            raise AssertionError("negative claim/privacy fixture was accepted")
        cases += 1
    if claim_errors("# Current\nQualified source publish.\n\n" + HISTORY +
                    "\nNo new clean build under this task."):
        raise AssertionError("explicitly bounded history was rejected")
    cases += 1
    source = ROOT / "README.md"
    for target in ("contributing.md", "CONTRIBUTING.md#nonexistent-anchor",
                   "docs/no-such-pla-file.md", "../outside.md"):
        if not link_error(source, target, {}):
            raise AssertionError("negative local link fixture was accepted: " + target)
        cases += 1
    if link_error(source, "CONTRIBUTING.md#current-handoff", {}):
        raise AssertionError("valid current handoff link was rejected")
    cases += 1
    if "tcp-measurement-contract--overlay-only" not in anchors(
            "### TCP measurement contract — overlay only\n"):
        raise AssertionError("documented heading slug was not recognized")
    cases += 1
    print(f"PASS: {cases} documentation guard self-tests.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true",
                        help="also check deterministic negative fixtures")
    args = parser.parse_args()
    if args.self_test:
        self_test()
    errors = check_documents()
    for error in errors:
        print("ERROR: " + error, file=sys.stderr)
    if not errors:
        print("PASS: documentation checks; remote links and product behavior not tested.")
    return bool(errors)


if __name__ == "__main__":
    sys.exit(main())
