---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Our logs show the bank's rate table being downloaded thousands of times an hour. Every InvoiceService and QuoteService builds its own CurrencyRates, and the web host creates those services for every request (see BillingModule). There must be only one CurrencyRates in the app. Make it a singleton.

Input files: Billing.slnx, src/Billing/Billing.csproj, src/Billing/BillingModule.cs, src/Billing/CurrencyRates.cs, src/Billing/InvoiceService.cs, src/Billing/QuoteService.cs, src/Billing/RateFeed.cs, tests/Billing.Tests/Billing.Tests.csproj, tests/Billing.Tests/BillingTests.cs
