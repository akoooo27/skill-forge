---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

A route-planning SaaS has to survive loss of its primary cloud region. The new contract calls for restoring assignment edits within 30 minutes and losing at most two minutes of acknowledged edits. We have one on-call engineer outside business hours. Review our cold standby runbook and propose a first production-ready recovery path. For the runbook as written, treat all listed durations as minutes, use the worst listed replica lag as the available estimate, and end with a one-line JSON object with current_rto_minutes and observed_rpo_minutes (both minutes).

Input files: dr-runbook.yml
