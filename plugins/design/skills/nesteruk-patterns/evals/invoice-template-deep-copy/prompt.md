---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Users start new invoices from saved templates. Add TemplateLibrary.CreateInvoiceFrom(string templateName) that returns an InvoiceTemplate the user can then edit freely. Edits must never leak back into the saved template; that exact bug bit us in the old system. How should copying work here? Implement it.

Input files: Billing.slnx, src/Billing/Address.cs, src/Billing/Billing.csproj, src/Billing/InvoiceTemplate.cs, src/Billing/LineItem.cs, src/Billing/TemplateLibrary.cs, tests/Billing.Tests/Billing.Tests.csproj, tests/Billing.Tests/InvoiceTemplateTests.cs
