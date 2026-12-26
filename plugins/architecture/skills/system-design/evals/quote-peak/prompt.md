---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

You are the principal engineer advising the incident commander for the ASP.NET Core Quote API. Decide what to change in the next ten minutes, in what order, and what evidence would make you hold, tighten, or relax those controls. Explain the throughput collapse and assess the proposed jump to 16 pods. Then recommend a lasting correction and explain how you would verify it before restoring full admission. Use only the supplied evidence. Make any assumptions explicit and keep your response to 550 words. End with a one-line JSON object containing numeric values for db_demand_at_admission (connections), partner_attempts_at_admission (attempts/s), and db_budget_after_scale (connections). For the first two, project all currently admitted requests through the path at the measured per-lease mean and attempt ratio. For the third, report the signed unused SQL connection allocation with 16 serving pods.

Input files: incident.txt, QuoteEndpoint.cs, operations.txt, rollout.yaml
