"""Challenge one direct table mapping at one rollout stage. No database access."""
import argparse
import re


def tokens(text):
    items = text.split()
    if len(set(items)) != len(items) or not all(re.fullmatch(r"[A-Za-z_]\w*", s) for s in items):
        raise ValueError("Use distinct simple aliases separated by spaces")
    return set(items)


def check(columns, requires, reads_ready, read=None, insert=None, update=None):
    columns, required, ready = map(tokens, (columns, requires, reads_ready))
    if not columns or not (required | ready) <= columns:
        raise ValueError("Required and read-ready fields must belong to this schema")
    if read is None and insert is None and update is None:
        raise ValueError("Describe at least one actual statement")
    errors = []
    for operation, names in (("read", read), ("insert", insert), ("update", update)):
        if names is None:
            continue
        used = tokens(names)
        problems = [("absent", used - columns)]
        if operation == "read":
            problems.append(("unverified", (used & columns) - ready))
        if operation == "insert":
            problems.append(("omitted", required - used))
        for reason, fields in problems:
            if fields:
                errors.append(f"{operation} {reason} " + " ".join(sorted(fields)))
    return errors


def test():
    args = ("old new", "old", "old")
    assert check(*args, read="old", insert="old new") == []
    assert check(*args, read="new", insert="new") == ["read unverified new", "insert omitted old"]
    assert check("old new", "new", "new", read="new", insert="new") == []
    assert check("new", "new", "new", update="old new") == ["update absent old"]
    assert check("id64", "id64", "id64", read="id32") == ["read absent id32"]
    assert check("old", "old", "", insert="") == ["insert omitted old"]
    try:
        check("old", "missing", "old", read="old")
    except ValueError:
        pass
    else:
        raise AssertionError("Invalid schema accepted")
    print("PASS historical, transitional, final and invalid stages")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--self-test", action="store_true")
    for key in ("columns", "requires", "ready", "read", "insert", "update"):
        parser.add_argument("--" + key, help="Quoted space-separated aliases")
    args = parser.parse_args()
    if args.self_test:
        test()
    else:
        if None in (args.columns, args.requires, args.ready):
            parser.error("--columns, --requires and --ready are required, use '' for an empty set")
        try:
            errors = check(args.columns, args.requires, args.ready, args.read, args.insert, args.update)
        except ValueError as error:
            parser.error(str(error))
        if errors:
            raise SystemExit("\n".join(errors))
        print("No contradiction among supplied field sets. Verify actual SQL, values and constraints.")
