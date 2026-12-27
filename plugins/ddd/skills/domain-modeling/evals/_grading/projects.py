"""Inspect every submitted source change, then verify a reviewed project in scratch."""
import argparse
import difflib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

from campaign import lock, read_subjects
from runner import HERE, PIN, digest, load, require

ALLOWED = {
    "eshop-lines": {"src/Ordering.Domain/AggregatesModel/OrderAggregate/" + name
                    for name in ("Order.cs", "OrderItem.cs")},
    "lending": {"lending.py"},
}


def files(root):
    return {p.relative_to(root).as_posix(): p for p in root.rglob("*") if p.is_file()}


def changes(before, after, case):
    digest(after)  # reject symlinks, including in build outputs
    old, new = files(before), files(after)
    diff = set()
    for name in sorted(old.keys() | new.keys()):
        if name not in old and case == "eshop-lines" and (
                name.startswith(("NuGetScratch/lock/", ".dotnet/lockfiles/", "Library/Application Support/Microsoft/DeveloperTools/"))
                or name.endswith(".local/share/NuGet/Migrations/1")):
            print("Excluded SDK output", name)
            continue
        require(name in old and name in new, f"Added or removed file {name}")
        if old[name].read_bytes() != new[name].read_bytes():
            require(name in ALLOWED[case], f"Unexpected edit {name}")
            diff.add(name)
            print("".join(difflib.unified_diff(old[name].read_text().splitlines(True),
                                                new[name].read_text().splitlines(True), name, name)))
    require(diff, "No changes")
    return diff


def verify(root, arm, case, checkout, approved):
    cfg = load(root / "manifest.json")
    require(cfg == lock(root, cfg["arms"], cfg["natural"], cfg.get("embedded", False)), "Manifest mismatch")
    folder = root / "inputs" / case
    require(arm in cfg["arms"], "Unknown arm")
    read_subjects(root, cfg, folder, set())
    source = root / "answers" / case / arm / "project"
    original = folder / "files"
    with tempfile.TemporaryDirectory() as tmp:
        submitted = Path(tmp) / "submitted"
        digest(source)
        shutil.copytree(source, submitted)
        changed = changes(original, submitted, case)
        fingerprint = digest(submitted)
        print("Submitted project SHA-256", fingerprint, flush=True)
        if not approved:
            return
        require(fingerprint == approved, "Unreviewed project")
        if case == "lending":
            subprocess.run([sys.executable, "-B", "-m", "unittest", "discover"], cwd=submitted, check=True)
            subprocess.run([sys.executable, "-B", HERE / "test_lending.py"], check=True,
                           env=dict(os.environ, LENDING_PROJECT=str(submitted)))
        else:
            require(checkout, "Supply --checkout pointing to the clean pinned repo")
            clone = Path(tmp) / "candidate"
            subprocess.run(["git", "clone", "-q", "--no-hardlinks", checkout, clone], check=True)
            subprocess.run(["git", "checkout", "-q", "--detach", PIN], cwd=clone, check=True)
            for name in changed:
                require(digest(clone / name) == digest(original / name), "Source pin mismatch")
                shutil.copyfile(submitted / name, clone / name)
            subprocess.run([sys.executable, "-B", HERE / "eshop/verify.py", checkout, clone], check=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    parser.add_argument("arm")
    parser.add_argument("case", choices=ALLOWED)
    parser.add_argument("--checkout", type=Path)
    parser.add_argument("--reviewed-sha256")
    args = parser.parse_args()
    verify(args.root.resolve(), args.arm, args.case, args.checkout, args.reviewed_sha256)
