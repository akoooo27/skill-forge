---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

We're moving our payments to AcmePay. Their SDK is vendored under src/Payments/Vendor/AcmePay. Checkout depends on IPaymentGateway and should keep doing so.

Requirements:
- AcmePay charges in minor units (cents) with ISO currency codes; our Money is a decimal amount plus currency.
- Transient failures (AcmeTransientException) must be retried, up to 3 attempts in total.
- Compliance needs every charge attempt written to the audit log (IAuditLog), including the failed ones.

How should this be designed? Implement it.

Input files: Payments.slnx, src/Payments/CheckoutService.cs, src/Payments/IAuditLog.cs, src/Payments/IPaymentGateway.cs, src/Payments/Money.cs, src/Payments/Payments.csproj, src/Payments/Vendor/AcmePay/AcmePayClient.cs, src/Payments/Vendor/AcmePay/README.md, tests/Payments.Tests/CheckoutServiceTests.cs, tests/Payments.Tests/Payments.Tests.csproj
