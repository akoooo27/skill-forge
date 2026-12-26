"""Tie grading inputs and decisions to their recorded Codex sessions."""
import json

from grade import arithmetic, judge_prompt


def _unique(items):
    obj = dict(items)
    if len(items) != len(obj):
        raise ValueError("Duplicate JSON key in evidence")
    return obj


def parse(text):
    return json.loads(text, object_pairs_hook=_unique)


def same(left, right):
    # JSON booleans must not compare equal to 0 or 1.
    return json.dumps(left, sort_keys=True, allow_nan=False) == json.dumps(right, sort_keys=True, allow_nan=False)


def session_text(run, seen, *, judge, settings):
    """Require one completed turn, distinct identity and matching recorded output."""
    path = run / ("grader.jsonl" if judge else "trace.jsonl")
    events = [parse(line) for line in path.read_text().splitlines()]
    markers = [e.get("type") for e in events if e.get("type", "").startswith(("turn.", "thread."))]
    if markers != ["thread.started", "turn.started", "turn.completed"] or events[-1]["type"] != "turn.completed":
        raise ValueError(f"Expected one complete session in {path}")
    ident = events[0].get("thread_id")
    if not isinstance(ident, str) or not ident.strip() or ident in seen:
        raise ValueError(f"Missing or repeated thread identity in {path}")
    seen.add(ident)
    timing = parse((run / ("grader_timing.json" if judge else "timing.json")).read_text())
    usage = events[-1].get("usage", {})
    if ((timing.get("model"), timing.get("effort")) != settings
            or not {"input_tokens", "cached_input_tokens", "output_tokens"} <= usage.keys()
            or any(type(v) is not int or v < 0 or not same(timing.get(k), v) for k, v in usage.items())
            or usage["cached_input_tokens"] > usage["input_tokens"]
            or type(timing.get("duration_ms")) is not int or not 0 <= timing["duration_ms"] <= 300000):
        raise ValueError(f"Invalid timing, settings or usage in {path}")
    items = [e["item"] for e in events if e["type"] == "item.completed"]
    if judge and any(i["type"] != "agent_message" for i in items):
        raise ValueError(f"Unexpected grader tool call in {path}")
    finals = [i["text"] for i in items if i["type"] == "agent_message" and i.get("phase") != "commentary"]
    if len(finals) != 1 or not finals[0].strip():
        raise ValueError(f"Expected exactly one final message in {path}")
    if judge:
        return finals[0].strip().removeprefix('```json').removesuffix('```')
    return finals[0] + "\n"


def check_session(run, seen, *, judge, settings):
    text = session_text(run, seen, judge=judge, settings=settings)
    if judge:
        final = parse(text)
        if not same(final, parse((run / "llm_grading.json").read_text())):
            raise ValueError(f"Judgment differs from trace in {run}")
        return final
    answer = (run / "outputs/answer.md").read_text()
    if answer != text:
        raise ValueError(f"Answer differs from trace in {run}")
    return answer


def check_case(base, arms, graders, seen):
    case = parse((base / "eval_metadata.json").read_text())
    answers = {}
    for arm in arms:
        run = base / arm
        answer = check_session(run, seen, judge=False, settings=("gpt-6.3-astra", "high"))
        checks = arithmetic(answer, case["numbers"])
        if not same(checks, parse((run / "script_grading.json").read_text())):
            raise ValueError(f"Numeric evidence differs from answer in {run}")
        answers[arm] = dict(answer=answer, numeric=checks)
    for folder in graders:
        mapping = parse((folder / "private_order.json").read_text())
        if sorted(mapping.values()) != sorted(arms):
            raise ValueError(f"Invalid assignment in {folder}")
        prompt = judge_prompt(case, {k: answers[a] for k, a in mapping.items()})
        if prompt != (folder / "grader_prompt.txt").read_text():
            raise ValueError(f"Unexpected judgment input in {folder}")
        check_session(folder, seen, judge=True, settings=("gpt-6.2-sol", "medium"))
