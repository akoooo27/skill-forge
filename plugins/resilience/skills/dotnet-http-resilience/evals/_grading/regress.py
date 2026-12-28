"""Validate a checkout from clean temporary build directories. No live model calls or plugin installs."""
import argparse
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
from check_practice import check
from validate import HERE, PLUGIN, ROOT, SKILL


def run(*args, cwd=ROOT, env=None, capture=False, timeout=180):
    print("+", *args, flush=True)
    result = subprocess.run(args, cwd=cwd, env=env, timeout=timeout, check=True,
                            text=True, capture_output=capture)
    return result.stdout


def controls():
    fixture = HERE.parent / "checkout"
    negative = subprocess.run([sys.executable, "-B", HERE / "check.py", fixture],
                              timeout=150, text=True, capture_output=True)
    if negative.returncode == 0 or "Case 503-zero: sends=4, result=Declined" not in negative.stdout + negative.stderr:
        raise RuntimeError("The unsafe fixture must fail specifically on four charge sends and false decline")
    print("Negative checkout control rejected for the expected reason")
    reference = (HERE / "ReferenceCheckout.cs").read_text()
    trusted = check(reference)
    if trusted["status"] != "pass":
        raise RuntimeError("Trusted positive checkout control failed")
    mutations = [
        ("AllowAutoRedirect = false", "AllowAutoRedirect = true", "behavior", "non-redirecting"),
        (".ConfigurePrimaryHttpMessageHandler", ".ConfigureAdditionalHttpMessageHandlers((h, _) => h.Clear())"
         ".ConfigurePrimaryHttpMessageHandler", "behavior", "signing handler"),
        ("AllowAutoRedirect = false });", "AllowAutoRedirect = false }).AddStandardResilienceHandler();",
         "replay", "sends=4"),
        ("_ => Result.Unknown", "_ => Result.Confirmed", "false-success", "result=Confirmed"),
        ("when (!ct.IsCancellationRequested)", "", "behavior", "cancellation was swallowed"),
        ("FromSeconds(2)", "FromSeconds(3)", "behavior", "Exceeded two-second step"),
    ]
    # Each defective client replays in exactly one case. A blanket retry bug would
    # fail on 503-zero and leave the other nine branches untested.
    conditions = {
        "absent": '!response.Headers.Contains("Retry-After")',
        "zero": 'response.Headers.RetryAfter?.Delta == TimeSpan.Zero',
        "positive-seconds": 'response.Headers.RetryAfter?.Delta > TimeSpan.Zero',
        "malformed": 'response.Headers.Contains("Retry-After") && response.Headers.RetryAfter is null',
        "http-date": 'response.Headers.RetryAfter?.Date is not null',
    }
    anchor = "AllowAutoRedirect = false });"
    for status in (503, 429):
        for variant, condition in conditions.items():
            handler = """AllowAutoRedirect = false }).AddStandardResilienceHandler(o =>
            {
                o.Retry.MaxRetryAttempts = 1;
                o.Retry.Delay = TimeSpan.Zero;
                o.Retry.UseJitter = false;
                o.Retry.ShouldRetryAfterHeader = false;
                o.Retry.ShouldHandle = args => new(args.Outcome.Result is { } response &&
                    (int)response.StatusCode == %d && %s);
            });""" % (status, condition)
            mutations.append((anchor, handler, "replay", f"Case {status}-{variant}: sends=2"))
    for original, replacement, kind, expected in mutations:
        if reference.count(original) != 1:
            raise RuntimeError("Stale checkout mutation")
        observation = check(reference.replace(original, replacement))
        if observation["status"] != kind or expected not in observation["detail"]:
            raise RuntimeError(f"Incorrect mutation classification {observation}")
        print("Rejected checkout mutation", observation["detail"], flush=True)


def catalogs(work):
    run("claude", "plugin", "validate", "--strict", ".")
    run("claude", "plugin", "validate", "--strict", "plugins/resilience")
    home = work / "codex-home"
    home.mkdir()
    env = dict(os.environ, CODEX_HOME=str(home))
    run("codex", "plugin", "marketplace", "add", str(ROOT), env=env)
    listing = json.loads(run("codex", "plugin", "list", "--available", "--json", "--marketplace",
                             "skill-forge", env=env, capture=True))
    item, = (p for p in listing["available"] if p["pluginId"] == "resilience@skill-forge")
    version = json.loads((PLUGIN / ".codex-plugin/plugin.json").read_text())["version"]
    if item["installed"] or item["version"] != version or Path(item["source"]["path"]).resolve() != PLUGIN:
        raise RuntimeError("Codex did not resolve the expected local version")
    print(f"Codex catalog offers resilience@skill-forge {version}")


def verify(work, args):
    run(sys.executable, "-B", HERE / "validate.py")
    run(sys.executable, "-B", "-m", "unittest", "test_grading", cwd=HERE)
    examples = work / "examples"
    shutil.copytree(SKILL / "references/examples", examples,
                    ignore=shutil.ignore_patterns("bin", "obj", "__pycache__", "TestResults"))
    for project in ("Tests", "Compatibility", "Host", "Telemetry", "Recovery", "Load",
                    "Sdk", "Reload", "Http2", "Transfers", "Fleet"):
        run("dotnet", "build", project, "-c", "Release", "-warnaserror", cwd=examples)
        if project == "Tests":
            run("dotnet", "run", "--project", "Clients", "-c", "Release", "--no-build", cwd=examples)
            run("dotnet", "test", project, "-c", "Release", "--no-build", cwd=examples)
        elif project == "Compatibility":
            for major in ([8, 10, 11] if args.full else [11]):
                host = getattr(args, f"dotnet{major}", None) or "dotnet"
                run(host, f"Compatibility/bin/Release/net{major}.0/Compatibility.dll", cwd=examples)
        else:
            command = ["dotnet", "run", "--project", project, "-c", "Release", "--no-build"]
            run(*command, cwd=examples, timeout=180 if project == "Recovery" else 60)
            if project == "Load" and args.full:
                run(*command, "--", "--long", cwd=examples, timeout=60)
    controls()
    if args.full:
        run(sys.executable, "-B", "Proxy/run.py", "--devproxy", args.devproxy or "devproxy", cwd=examples)
        catalogs(work)
    else:
        print("Use --full to execute the older runtimes, long load, Dev Proxy and both CLI catalog checks")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--full", action="store_true")
    for name in ("dotnet8", "dotnet10", "devproxy"):
        parser.add_argument("--" + name, type=lambda s: str(Path(s).resolve()), metavar="PATH")
    options = parser.parse_args()
    if not options.full and any((options.dotnet8, options.dotnet10, options.devproxy)):
        parser.error("Executable overrides require --full")
    with tempfile.TemporaryDirectory() as temp:
        verify(Path(temp).resolve(), options)
    print("All requested checks passed")
