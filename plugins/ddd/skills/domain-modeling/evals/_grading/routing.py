"""Separate description discrimination from observed autonomous loading."""
import random
import re
import sys
from pathlib import Path

from runner import HERE, SKILL, SUBJECT, digest, load, parse, require, run, save, session


def catalog():
    result = {}
    for category in ("ddd", "architecture", "testing", "design", "api"):
        path = next((SKILL.parents[2] / category / "skills").glob("*/SKILL.md"))
        result[category] = path.read_text().split("---", 2)[1].strip()
    return result


def trial(root):
    cases = load(HERE / "activation.json")
    prompts = {k: v for group in cases.values() for k, v in group.items()}
    descriptions = catalog()
    if not root.exists():
        root.mkdir(parents=True)
        order = list(descriptions)
        sequence = list(prompts)
        random.SystemRandom().shuffle(order)
        random.SystemRandom().shuffle(sequence)
        save(root / "inputs.json", dict(order=order, sequence=sequence, descriptions=descriptions,
                                         prompts=prompts, cases=digest(HERE / "activation.json")))
    data = load(root / "inputs.json")
    require(descriptions == data["descriptions"] and prompts == data["prompts"]
            and data["cases"] == digest(HERE / "activation.json"), "Inputs differ")
    seen = set()
    for i in (0, 1):
        order = data["order"][::1 if i == 0 else -1]
        prompt = ("For each request pick the single most relevant skill category from this catalog or none. "
                  "Output only a JSON array of category strings in request order. Do not use tools.\n\n"
                  + "\n\n".join(f"Category {key}\n{descriptions[key]}" for key in order)
                  + "\n\nRequests\n" + "\n".join(prompts[k] for k in data["sequence"]))
        folder = root / str(i)
        if not folder.exists():
            run(folder, prompt, SUBJECT, judge=True)
        require((folder / "prompt.txt").read_text() == prompt, "Changed input")
        labels = parse(session(folder, seen, SUBJECT, True))
        require(type(labels) is list and len(labels) == len(prompts), "Invalid predictions")
        # Models can choose the unambiguous skill name instead of its plugin category.
        aliases = {re.search(r"^name: (.+)$", desc, re.M)[1]: key for key, desc in descriptions.items()}
        labels = [aliases.get(label, label) for label in labels]
        require(set(labels) <= set(order + ["none"]), "Unknown category")
        results = dict(zip(data["sequence"], labels))
        print(results, "FP", sum(results[k] == "ddd" for k in cases["negative"]),
              "FN", sum(results[k] != "ddd" for k in cases["positive"]))


if __name__ == "__main__":
    trial(Path(sys.argv[1]))
