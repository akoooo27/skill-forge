---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Our dashboard widgets all hold references to each other (see DashboardFactory), and ROADMAP.md has two more widgets coming. Every new widget means editing all the others. Restructure this so widgets don't need to know about each other. Keep DashboardFactory.Create, DashboardView and the widgets' public methods working the way the tests use them, and keep the tests green.

Input files: Dashboard.slnx, src/Dashboard/Dashboard.csproj, src/Dashboard/DashboardFactory.cs, src/Dashboard/Order.cs, src/Dashboard/ROADMAP.md, src/Dashboard/Widgets/OrdersTable.cs, src/Dashboard/Widgets/RegionFilter.cs, src/Dashboard/Widgets/SalesChart.cs, src/Dashboard/Widgets/SummaryBar.cs, tests/Dashboard.Tests/Dashboard.Tests.csproj, tests/Dashboard.Tests/DashboardTests.cs
