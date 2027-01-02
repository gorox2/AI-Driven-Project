"""Codex command hooks for the Cave of Gold checkout."""

import hashlib
import json
import re
import subprocess
import sys
import tempfile
import time
import xml.etree.ElementTree as ET
from pathlib import Path


PROJECT = Path(__file__).resolve().parents[2] / "AI_Driven_CaveOfGold"
PROTECTED = re.compile(r"\.(?:unity|prefab|asset)(?![\w.])", re.IGNORECASE)
PATCH_TARGET = re.compile(r"^\*\*\* (?:Add File|Update File|Delete File|Move to): (.+)$", re.M)
READ_COMMAND = re.compile(
    r"^\s*(?:Get-Content|Get-Item|Get-ChildItem|Test-Path|Select-String|rg|cat|ls|"
    r"type|head|tail|diff|git\s+(?:diff|show|status|ls-files))(?=\s|$)", re.I
)
# Permit a literal filename in a message without allowing shell expressions.
LITERAL_OUTPUT = re.compile(r"^\s*(?:Write-Output|echo)\s+(['\"]?)[\w .:/\\-]+\1\s*$", re.I)
UNITY_COMMAND = re.compile(r"^\s*unity(?:\.exe)?\s+command(?=\s|$)", re.I)
RAW_WRITE = re.compile(
    r"[<>;|&`\r\n]|\$\(|--(?:output|pre|ext-diff|textconv)\b|"
    r"\b(?:Out-File|Set-Content|Add-Content|WriteAll\w*|AppendAll\w*|"
    r"StreamWriter|FileStream|Invoke-Expression)\b", re.I
)


def protected_edit(event):
    name = event["tool_name"]
    arguments = event["tool_input"]
    command = arguments.get("command", "") if isinstance(arguments, dict) else ""

    if name == "apply_patch":
        return any(PROTECTED.search(path) for path in PATCH_TARGET.findall(command))
    if name == "Bash":
        if not PROTECTED.search(command):
            return False
        # Allow single read-only commands and Editor commands that reference assets.
        return bool(RAW_WRITE.search(command) or not (
            READ_COMMAND.match(command) or LITERAL_OUTPUT.fullmatch(command) or UNITY_COMMAND.match(command)
        ))
    return bool(PROTECTED.search(json.dumps(arguments, ensure_ascii=False)))


def snapshot_path(event):
    key = json.dumps([str(PROJECT), event["session_id"], event["tool_use_id"]])
    return Path(tempfile.gettempdir()) / f"cave-of-gold-{hashlib.sha256(key.encode()).hexdigest()}.sha256"


def source_fingerprint():
    digest = hashlib.sha256()
    for directory in (PROJECT / "Assets", PROJECT / "Packages"):
        for source in sorted(directory.rglob("*")):
            if source.suffix.lower() != ".cs" or not source.is_file():
                continue
            try:
                contents = source.read_bytes()
            except FileNotFoundError:
                continue  # A concurrent tool removed or moved it during enumeration.
            digest.update(source.relative_to(PROJECT).as_posix().encode())
            digest.update(b"\0")
            digest.update(hashlib.sha256(contents).digest())
    return digest.hexdigest()


def unity(*arguments, timeout=25):
    result = subprocess.run(
        ["unity", "--format", "json", "--non-interactive", "--no-banner", *arguments],
        cwd=PROJECT, stdin=subprocess.DEVNULL, capture_output=True,
        encoding="utf-8", errors="replace", timeout=timeout, check=False,
    )
    try:
        payload = json.loads(result.stdout)
    except json.JSONDecodeError:
        payload = {}
        if arguments[:3] == ("command", "test", "list") and not result.returncode:
            # Unity lists tests as one JSON object per line when several are found.
            try:
                payload = [json.loads(line) for line in result.stdout.splitlines() if line.strip()]
            except json.JSONDecodeError as error:
                raise RuntimeError("Unity returned an invalid test list.") from error
    return result, payload


def editor(*arguments):
    return unity("command", *arguments, "--project-path", str(PROJECT),
                 "--caller", "plugin", "--skill", "unity-cli")


def diagnostics(result, payload):
    envelope = payload if isinstance(payload, dict) else {}
    reports = (envelope.get("data") or {}).get("errors", []) + envelope.get("errors", [])
    lines = [item.get("message", str(item)) if isinstance(item, dict) else str(item)
             for item in reports]
    compiler_lines = [line.strip() for line in result.stderr.splitlines()
                      if re.search(r"\berror CS\d+\b", line)]
    lines.extend(compiler_lines)
    if not lines:
        lines.append(result.stderr.strip()[-1500:] or f"Unity exited with code {result.returncode}.")
    return "\n".join(dict.fromkeys(lines))


def current_editor():
    result, status = unity("status", "--project-path", str(PROJECT))
    if not result.returncode and any(
        instance.get("state") != "ready" and not instance.get("safeMode")
        for instance in (status.get("data") or {}).get("instances", [])
    ):
        result, status = unity("status", "--project-path", str(PROJECT),
                               "--until-ready", "--timeout", "25", timeout=30)
    for instance in (status.get("data") or {}).get("instances", []):
        safe_mode = instance.get("safeMode")
        if isinstance(safe_mode, dict):
            errors = safe_mode.get("compileErrors", [])
            if errors:
                raise RuntimeError("Unity Safe Mode compiler diagnostics:\n" +
                                   "\n".join(map(str, errors)))
    if result.returncode == 0:
        return True
    no_instances = any(error.get("code") == "STATUS_NO_INSTANCES"
                       for error in status.get("errors", []))
    if no_instances and not status.get("warnings"):
        return False
    raise RuntimeError(diagnostics(result, status))


def compile_project(live):
    if live:
        result, payload = unity("recompile", "--project-path", str(PROJECT),
                                "--timeout", "90", timeout=100)
        return diagnostics(result, payload) if result.returncode else ""

    with tempfile.TemporaryDirectory(prefix="cave-of-gold-compile-") as directory:
        log = Path(directory) / "editor.log"
        result, payload = unity("run", str(PROJECT), "--timeout", "210",
                                "--log-file", str(log), "--no-tail", "--", "-nographics",
                                timeout=225)
        if log.exists():
            errors = [line.strip() for line in log.read_text(encoding="utf-8", errors="replace").splitlines()
                      if re.search(r"\berror CS\d+\b", line)]
            if errors:
                return "\n".join(dict.fromkeys(errors))
        return diagnostics(result, payload) if result.returncode else ""


def pipeline_disconnected(result, payload):
    return bool(result.returncode and (
        result.returncode == 12 or "no pipeline server is running yet" in diagnostics(result, payload).lower()
    ))


def editor_read(*arguments):
    # A script reload can temporarily stop serving Pipeline commands. Only retry reads.
    for attempt in range(4):
        result, payload = editor(*arguments)
        if not pipeline_disconnected(result, payload) or attempt == 3:
            return result, payload
        time.sleep(2)


def live_tests():
    result, status = editor_read("editor", "status")
    if result.returncode:
        raise RuntimeError(diagnostics(result, status))
    if status.get("playMode") != "stopped":
        raise RuntimeError("The Unity Editor must be out of Play Mode before the hook runs tests.")
    result, previous = editor_read("test", "status", "--detail", "summary")
    if result.returncode and previous.get("status") not in {"completed", "error", "cancelled", "no_tests"}:
        raise RuntimeError(diagnostics(result, previous))
    if previous.get("status") == "running":
        raise RuntimeError("A Unity test run is already in progress.")

    compile_errors = compile_project(live=True)
    if compile_errors:
        raise RuntimeError("Unity could not compile the project:\n" + compile_errors)

    result, inventory = editor_read("test", "list", "--mode", "all")
    if result.returncode:
        raise RuntimeError(diagnostics(result, inventory))
    tests = inventory if isinstance(inventory, list) else [inventory] if inventory else []
    # Pipeline 1.0 emits PascalCase inventory records, unlike test status.
    modes = {test.get("mode", test.get("Mode")) for test in tests
             if not test.get("explicit", test.get("Explicit", False))}
    if "EditMode" not in modes:
        raise RuntimeError("Unity found no runnable Edit Mode tests.")

    # Pipeline combines the result counts for mode=all. Run each mode separately
    # so a passing Play Mode test cannot satisfy the Edit Mode requirement.
    deadline = time.monotonic() + 420
    summary, failures = run_live_test_mode("editor", deadline)
    if not summary.get("passed") and not failures:
        failures.append("No Edit Mode tests passed. Check for skipped or inconclusive tests.")
    if "PlayMode" in modes:
        _, play_mode_failures = run_live_test_mode("playmode", deadline)
        failures.extend(play_mode_failures)
    return failures


def run_live_test_mode(mode, deadline):
    remaining = int(deadline - time.monotonic())
    if remaining <= 0:
        raise RuntimeError(f"Timed out before Unity could start {mode} tests.")
    result, status = editor("test", "run", "--mode", mode, "--async-tests", "true",
                            "--timeout", str(remaining))
    if result.returncode:
        raise RuntimeError(diagnostics(result, status))

    while time.monotonic() < deadline:
        time.sleep(2)
        result, status = editor("test", "status", "--detail", "failures")
        if pipeline_disconnected(result, status):
            continue
        state = status.get("status")
        if state == "completed":
            summary = status.get("summary", {})
            failed = summary.get("failed", 0)
            failures = [f"{test['fullName']}: {test.get('message') or 'Failed'}"
                        for test in status.get("results", [])]
            if failures or failed:
                return summary, failures or [f"{failed} Unity {mode} tests failed."]
            if result.returncode:
                raise RuntimeError(diagnostics(result, status))
            return summary, []
        if state in {"error", "cancelled", "no_tests"} or result.returncode:
            raise RuntimeError(status.get("message") or diagnostics(result, status))
    raise RuntimeError(f"Timed out waiting for Unity's {mode} tests.")


def batch_tests():
    failures = []
    problems = []
    edit_mode_passed = 0
    with tempfile.TemporaryDirectory(prefix="cave-of-gold-tests-") as directory:
        for mode in ("EditMode", "PlayMode"):
            report = Path(directory) / f"{mode}.xml"
            result, payload = unity("test", str(PROJECT), "--mode", mode,
                                    "--timeout", "295", "--output", str(report), timeout=310)
            mode_failures = []
            if report.exists():
                cases = list(ET.parse(report).iter("test-case"))
                if mode == "EditMode":
                    edit_mode_passed = sum(case.get("result") == "Passed" for case in cases)
                mode_failures = [
                    f"{mode} {case.get('fullname', case.get('name'))}: "
                    f"{case.findtext('failure/message') or 'Failed'}"
                    for case in cases if case.get("result") == "Failed"
                ]
            if mode_failures:
                failures.extend(mode_failures)
            elif result.returncode == 8:
                failures.append(f"{mode}: {diagnostics(result, payload)}")
            elif result.returncode:
                problems.append(f"{mode}: {diagnostics(result, payload)}")
            elif not report.exists():
                problems.append(f"{mode}: Unity did not write a test report.")
    if problems and not failures:
        raise RuntimeError("\n".join(problems))
    if not edit_mode_passed and not failures:
        raise RuntimeError("No Edit Mode tests passed.")
    return failures + problems


def hook(event):
    event_name = event["hook_event_name"]
    if event_name == "PreToolUse":
        if protected_edit(event):
            return {"hookSpecificOutput": {
                "hookEventName": event_name,
                "permissionDecision": "deny",
                "permissionDecisionReason": (
                    "Direct edits to .unity, .prefab and .asset files are blocked. Use the Unity Editor."
                ),
            }}
        snapshot_path(event).write_text(source_fingerprint(), encoding="ascii")
    elif event_name == "PostToolUse":
        snapshot = snapshot_path(event)
        try:
            before = snapshot.read_text(encoding="ascii")
        except FileNotFoundError:
            return {}
        snapshot.unlink()
        if before != source_fingerprint():
            errors = compile_project(current_editor())
            if errors:
                return post_feedback("Unity compile check failed:\n" + errors)
            return post_feedback("Unity compiled after the C# change.")
    elif event_name == "Stop":
        failures = live_tests() if current_editor() else batch_tests()
        if failures:
            return stop_feedback(event, "Unity test failures:\n" + "\n".join(failures))
    return {}


def stop_feedback(event, message):
    if event.get("stop_hook_active"):
        return {"systemMessage": message}
    return {"decision": "block", "reason": message}


def post_feedback(message):
    return {"hookSpecificOutput": {"hookEventName": "PostToolUse", "additionalContext": message}}


if __name__ == "__main__":
    event = json.load(sys.stdin)
    try:
        response = hook(event)
    except (OSError, RuntimeError, subprocess.TimeoutExpired, ET.ParseError) as error:
        message = f"Unity hook could not finish: {error}"
        if event["hook_event_name"] == "PostToolUse":
            response = post_feedback(message)
        elif event["hook_event_name"] == "Stop":
            response = stop_feedback(event, message)
        else:
            response = {"systemMessage": message}
    print(json.dumps(response))
