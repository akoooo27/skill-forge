---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Decide how we should run receipt posting through the recovery window in brief.md. Give the on-call lead a plan for each worker provisioning time, the last minute we can intervene with a deadline guarantee, and how to enforce the database limit during the changes. Minimize spend in each outcome. Use at most 550 words and end with a single-line JSON object containing numeric keys early_headroom_jobs, late_shortfall_jobs, and latest_order_minute. Headroom and shortfall are measured against the deadline with no database add-on.
