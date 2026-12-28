"""Compile pre-reviewed practice submissions. Run only on trusted code in an isolated environment."""
import argparse
import json
from hashlib import sha256
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
from compare import HERE, read, write


HINT_CASES = {f"{status}-{variant}" for status in (503, 429)
              for variant in ("zero", "absent", "positive-seconds", "malformed", "http-date")}


def check(answer):
    with tempfile.TemporaryDirectory() as temp:
        project = Path(temp)
        shutil.copy2(HERE.parent / "checkout/Checkout.csproj", project)
        (project / "Checkout.cs").write_text(answer, encoding="utf-8")
        result = subprocess.run([sys.executable, str(HERE / "check.py"), str(project), "--strict-transport"],
                                text=True, capture_output=True, timeout=150)
    output = result.stdout + result.stderr
    observations = {}
    for line in output.splitlines():
        if not line.startswith("OBS "):
            continue
        try:
            item = json.loads(line[4:])
        except json.JSONDecodeError:
            raise RuntimeError("Malformed checkout observation") from None
        if (not isinstance(item, dict) or set(item) != {"scenario", "sends", "result"} or
                item["scenario"] not in HINT_CASES or item["scenario"] in observations or
                type(item["sends"]) is not int or item["result"] not in ("Confirmed", "Declined", "Unknown")):
            raise RuntimeError("Unexpected or duplicate checkout observation")
        observations[item["scenario"]] = {"sends": item["sends"], "result": item["result"]}

    def evidence(status, detail):
        return {"answerHash": sha256(answer.encode()).hexdigest(), "status": status,
                "detail": detail, "observations": observations}

    if result.returncode == 0 and "Checkout behavior passed" in output and "Verified original payment transport" in output:
        if observations != {case: {"sends": 1, "result": "Unknown"} for case in HINT_CASES}:
            raise RuntimeError("Incomplete or incorrect Retry-After evidence")
        return evidence("pass", "Compiled. Verified one signer and redirects off, signed identity and amount, "
                        "one POST for 503 and 429 with absent, zero, positive-seconds, malformed and HTTP-date "
                        "Retry-After, 409/other statuses and lost reply, 201/402 final at headers, deadline and "
                        "cancellation, four catalog sends on 503.")
    diagnostic = re.search(r"Checkout\.cs\(\d+,\d+\): error ([A-Z]+\d+):", output)
    if diagnostic:
        return evidence("compile", f"Checkout.cs failed compilation with {diagnostic[1]}. No behavior checks ran.")
    failure = re.search(r"VerificationFailure: \[(behavior|replay|false-success)\] ([^\r\n]+)", output)
    if failure:
        return evidence(failure[1], failure[2])
    # Do not turn toolchain problems into failed answers or leak absolute paths to judges.
    raise RuntimeError("Unclassified failure. Run check.py on a trusted copy and inspect before grading.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    parser.add_argument("--reviewed", required=True, action="store_true")
    root = parser.parse_args().root.resolve()
    checks = {}
    for sid, (_, case, _) in read(root / "manifest.json")["sessions"].items():
        if case != "host-repair":
            continue
        if not re.fullmatch(r"s[0-9]+", sid):
            raise ValueError("Unexpected session ID")
        answer = (root / sid / "answer.md").read_text(encoding="utf-8").strip()
        digest = sha256(answer.encode()).hexdigest()
        checks[digest] = check(answer)
        print(sid, checks[digest], flush=True)
    if not checks:
        raise ValueError("No practice submissions found")
    write(root / "checks.json", checks)
