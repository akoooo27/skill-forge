# Worked decisions

Each example runs the SKILL.md procedure end to end on a small, realistic request, in a domain chosen not to overlap the eval cases. The domains, code and wording are the skill's own; the criteria they apply are cited to the book. Read the one closest to your situation before writing your report.

| File | Request | Outcome |
|---|---|---|
| `01-no-pattern-notifications.md` | "Send an email when an order ships; we may add SMS later. Which pattern?" | No pattern; what would change the answer |
| `02-media-player-state-and-strategy.md` | Player status `switch`es everywhere, plus a pluggable shuffle order | State (enum + switch expression) for status; a `Func` strategy for shuffle |
| `03-static-config-to-di-singleton.md` | `AppSettings.Instance` used everywhere, tests can't replace it | Singleton → interface + container lifetime |
| `04-blob-storage-adapter-and-decorators.md` | Vendor storage SDK behind our interface, plus caching and metrics | Adapter + Decorators (not Proxy, not Façade) |
| `05-shape-export-switch-vs-visitor.md` | Export a shape hierarchy to SVG and to JSON | Switch expression now; classic Visitor only under stated conditions |
