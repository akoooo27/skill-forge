---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Read src/Reporting/INCIDENT.md. Fix the design problem behind it so this class of mistake can't happen again, and tell me which pattern or principle applies.

Input files: Reporting.slnx, src/Reporting/INCIDENT.md, src/Reporting/Reporting.csproj, src/Reporting/ReportingModule.cs, src/Reporting/Storage/BundledTemplateStore.cs, src/Reporting/Storage/IFileStore.cs, src/Reporting/Storage/InMemoryFileStore.cs, src/Reporting/Storage/ReportPublisher.cs, src/Reporting/Storage/TemplateLoader.cs, tests/Reporting.Tests/Reporting.Tests.csproj, tests/Reporting.Tests/StorageTests.cs
