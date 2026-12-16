---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

In shared/Pricing we pass money around as a decimal plus a currency string, and last week an invoice added a EUR line to a USD total without anyone noticing (look at InvoiceTotals). Give money a proper type so mixing currencies can't happen silently, and move PriceList, InvoiceTotals and their callers onto it. Keep everything building and the tests green.

Input files: Pricing.slnx, legacy/PosBridge/PosBridge.csproj, legacy/PosBridge/PosPriceLookup.cs, shared/Pricing/InvoiceTotals.cs, shared/Pricing/PriceList.cs, shared/README.md, src/Pricing/CheckoutService.cs, src/Pricing/Pricing.csproj, tests/Pricing.Tests/Pricing.Tests.csproj, tests/Pricing.Tests/PricingTests.cs
