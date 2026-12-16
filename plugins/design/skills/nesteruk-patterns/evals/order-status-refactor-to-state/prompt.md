---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Order.cs has turned into a pile of switch statements on Status, and every time we add a rule somebody forgets to update one of the methods. Refactor it so the status rules live in one place.

Constraints: keep Order's public API and behaviour exactly as they are, the language version in Shop.csproj is pinned on purpose, and all existing tests must keep passing.

Input files: Shop.slnx, src/Shop/Order.cs, src/Shop/OrderStatus.cs, src/Shop/Shop.csproj, tests/Shop.Tests/OrderTests.cs, tests/Shop.Tests/Shop.Tests.csproj
