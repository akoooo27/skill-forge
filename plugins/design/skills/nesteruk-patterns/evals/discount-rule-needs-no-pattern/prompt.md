---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Product wants 10% off any order whose subtotal is over $100. The discount comes off the pre-tax subtotal, and tax is then charged on the discounted amount. Marketing says they'll "probably" want more discount types at some point (coupon codes, seasonal sales), but nothing is planned yet.

Which design pattern should I use for this? Go ahead and implement it in the project, then tell me what you chose and why.

Input files: Checkout.slnx, src/Checkout/Checkout.csproj, src/Checkout/OrderLine.cs, src/Checkout/OrderTotals.cs, tests/Checkout.Tests/Checkout.Tests.csproj, tests/Checkout.Tests/OrderTotalsTests.cs
