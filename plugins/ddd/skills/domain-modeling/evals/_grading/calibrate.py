"""Prepare reversed grader controls. Keep labels outside both judge sessions."""
import random
import sys
from pathlib import Path
from runner import HERE, JUDGE, load, parse, run, save, session
from rubric import grade, packet

root = Path(sys.argv[1])
data = load(HERE / "calibration.json")
if not root.exists():
    root.mkdir(parents=True)
    names = list(data["samples"])
    random.SystemRandom().shuffle(names)
    save(root / "order.json", names)
names = load(root / "order.json")
seen = set()
misses = []
for i, order in enumerate([names, names[::-1]]):
    path = root / str(i)
    answers = {key: data["samples"][name][0] for key, name in zip("ABCDE", order)}
    prompt = packet(data["prompt"], data, answers)
    if not path.exists():
        run(path, prompt, JUDGE, judge=True)
    if (path / "prompt.txt").read_text() != prompt:
        raise ValueError("Changed calibration")
    results = grade(parse(session(path, seen, JUDGE, True)), answers, data)
    for name, result in zip(order, (results[k] for k in answers)):
        observed = [result["scores"]["decision"][0], result["critical"], result["excess"]]
        if observed != data["samples"][name][1:]:
            misses.append((i, name, observed))
print("Calibration discrepancies", misses)
sys.exit(bool(misses))
