# shared/

Code in this folder is compiled into two products:

- `src/Pricing` (net11.0), the web shop.
- `legacy/PosBridge` (netstandard2.0, C# 10, no implicit usings), loaded by the in-store POS client on .NET Framework 4.8.

Keep everything here buildable by both. Build `legacy/PosBridge` before you push: it is not in `Pricing.slnx`, and its CI runs separately (and late).
