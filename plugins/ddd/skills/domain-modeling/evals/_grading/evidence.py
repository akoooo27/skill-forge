"""Apply separately reviewed quote corrections without changing scores or judgments."""
from runner import digest, load, require


def review_quotes(root, case, index, raw, answers):
    log = root / "quote-review" / case / f"{index}.json"
    if not log.exists():
        return []
    review = load(log)
    trace = root / "judges" / case / str(index) / "trace.jsonl"
    require(review["trace"] == digest(trace), "Review belongs to another judgment")
    applied = []
    for entry in review["corrections"]:
        letter, dim = entry["letter"], entry["dimension"]
        score = raw[letter]["scores"][dim]
        before, after = score[1], entry["literal"]
        require(before and before == entry["original"] and before not in answers[letter],
                "Only an unsupported excerpt can be replaced")
        require(after.strip() and after in answers[letter] and entry["reason"].strip(),
                "Replacement needs evidence and a reason")
        score[1] = after
        applied.append(dict(case=case, judge=index, **entry))
    return applied
