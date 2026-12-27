"""Compare two half-open time windows on small, synthetic samples. No database access."""
import argparse
from datetime import datetime, timezone
import re


def instant(text):
    # Reject higher precisions instead of letting datetime silently truncate them.
    if not re.fullmatch(r"\d{4}-\d\d-\d\dT\d\d:\d\d(?::\d\d(?:\.\d{1,6})?)?(?:Z|[+-]\d\d:\d\d)", text):
        raise ValueError("Expected offset ISO time with up to six fractional digits")
    if not text.endswith("Z") and (int(text[-5:-3]) > 23 or int(text[-2:]) > 59):
        raise ValueError("Invalid offset")
    return datetime.fromisoformat(text.replace("Z", "+00:00")).astimezone(timezone.utc)


def compare(intervals, samples):
    bounds = [tuple(map(instant, pair)) for pair in intervals]
    if any(start >= stop for start, stop in bounds):
        raise ValueError("Each start must precede its end")
    values = [(instant(t), int(n)) for t, n in samples]
    return [([i for i, (t, _) in enumerate(values, 1) if start <= t < end],
             sum(n for t, n in values if start <= t < end)) for start, end in bounds]


def test():
    ranges = [("2031-08-01T00:00Z", "2031-08-02T00:00Z"),
              ("2031-08-01T00:00+02:00", "2031-08-02T00:00+02:00")]
    rows = [("2031-07-31T22:00Z", 2), ("2031-08-01T00:00Z", 4),
            ("2031-08-01T21:59:59.999999Z", -1), ("2031-08-01T22:00Z", 8),
            ("2031-08-02T00:00Z", 16)]
    if compare(ranges, rows) != [([2, 3, 4], 11), ([1, 2, 3], 5)]:
        raise AssertionError("boundary or aggregate mismatch")
    for bad in ("2031-08-01T00:00", "2031-08-01T00:00:00.0000001Z", "2031-08-01T00:00+02:99"):
        try:
            instant(bad)
        except ValueError:
            continue
        raise AssertionError("accepted ambiguous or invalid time")
    print("PASS offset, start, end, precision and sums")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for flag in ("old", "new"):
        parser.add_argument("--" + flag, nargs=2, metavar=("START", "END"))
    parser.add_argument("--row", nargs=2, action="append", metavar=("TIME", "INTEGER"))
    parser.add_argument("--self-test", action="store_true")
    args = parser.parse_args()
    if args.self_test:
        test()
    elif not all((args.old, args.new, args.row)):
        parser.error("Provide --old, --new and one or more --row arguments")
    else:
        try:
            for label, (rows, total) in zip(("old", "new"), compare([args.old, args.new], args.row)):
                print(f"{label} rows={rows} count={len(rows)} sum={total}")
        except (ValueError, OverflowError) as exc:
            parser.error(str(exc))
