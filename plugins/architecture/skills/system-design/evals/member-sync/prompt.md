---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

We want the loyalty team to own membership status without coordinating every release with the .NET billing monolith. Our first ticket proposes an ASP.NET Core membership service and backfilling its database from SQL Server. Billing cannot stop during the move, and a duplicate downgrade can revoke points. Review our transition plan and suggest a sequence we can ship in normal weekly releases. Use the attached EF Core handler to sketch what you'd change in Billing.Api and what you'd run in the .NET worker to keep the backfill current. Include a small C# sketch and show where the relevant database transactions begin and end.

Input files: migration.md, Billing.Api/Membership/ChangeMemberStatus.cs
