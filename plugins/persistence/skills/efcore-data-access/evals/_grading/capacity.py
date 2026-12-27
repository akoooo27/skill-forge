"""Supplementary paired diagnostic for difficult reviews. Never an acceptance wave."""
import sys

import bench

if __name__ == "__main__":
    if len(sys.argv) < 3 or not sys.argv[2].startswith("capacity-"):
        sys.exit("Use a new capacity-... run name. Commands otherwise match bench.py.")
    bench.PROTOCOL["subjects"] = {"model": "gpt-6.2-sol", "effort": "medium"}
    sys.exit(bench.main())
