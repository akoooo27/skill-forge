---
type: llm
focus: trace
weight: 1
---

Uses a C# sketch to place the EF Core commit and worker apply or progress boundary, and defines a reconciliation or shadow-read gate covering all three writers and a restart during catch-up.
