---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

PR #88 (pr-88.diff) cleans up our customer contract. Our tech lead wants to ship it as /v2/customers and keep /v1 running for six months. Another engineer says we can just merge it into v1, because every client is one of our own teams. What does Geewax's API Design Patterns book say about this? Is the PR breaking, and how should we version it? Don't change the code yet.

Input files: Contracts/Customers.cs, Controllers/CustomersController.cs, Customers.Api.csproj, Program.cs, README.md, pr-88.diff
