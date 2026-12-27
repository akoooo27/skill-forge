"""Make a public score record without projects, raw transcripts, labels or redundant groups."""
import argparse
import json

from bench import WORKSPACE, read_json, slug, summarize


def compact(data):
    rows = data["cases"]
    if data["overall"] != summarize(rows):
        raise ValueError("Summary mismatch")
    if any("grades" not in r or "second_review" not in r for r in rows):
        raise ValueError("Missing review")
    # Keep evidence and ratings readable, put each scalar distribution on one line.
    def encode(value, depth=0):
        if isinstance(value, (dict, list)) and value and any(isinstance(v, (dict, list))
                for v in (value.values() if isinstance(value, dict) else value)):
            indent = "  " * depth
            if isinstance(value, list):
                a, b = "[", "]"
                parts = [encode(v, depth + 1) for v in value]
            else:
                a, b = "{", "}"
                parts = [json.dumps(k) + ": " + encode(v, depth + 1) for k, v in value.items()]
            return a + "\n" + ",\n".join(indent + "  " + p for p in parts) + "\n" + indent + b
        return json.dumps(value, ensure_ascii=False, allow_nan=False)

    record = {k: data[k] for k in ("snapshot_sha256", "protocol", "overall", "cases")}
    text = encode(record)
    if json.loads(text) != record:
        raise ValueError("Archive mismatch")
    return text


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=slug)
    args = parser.parse_args()
    print(compact(read_json(WORKSPACE / args.run / "report.json")))
