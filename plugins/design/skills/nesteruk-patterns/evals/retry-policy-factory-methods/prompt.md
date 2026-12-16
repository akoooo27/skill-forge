---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

People keep creating RetryPolicy with the wrong arguments. Look at the constructor and ClientDefaults: the meaning of `a`, `b` and `cap` depends on the BackoffKind, and three bugs this quarter came from mixing them up. Make RetryPolicy hard to misuse. The three ClientDefaults policies must behave exactly as they do now.

Input files: Resilience.slnx, src/Resilience/BackoffKind.cs, src/Resilience/ClientDefaults.cs, src/Resilience/Resilience.csproj, src/Resilience/RetryPolicy.cs, tests/Resilience.Tests/Resilience.Tests.csproj, tests/Resilience.Tests/RetryPolicyTests.cs
