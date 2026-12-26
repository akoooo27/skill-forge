---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

We run ticketing for a regional arena and have one chance to get the next on-sale right. Could you sketch a design we can implement with the stack in the launch note? Promoters need a predictable opening, and support is still sorting out people who were charged for seats that went to someone else. Give us something engineering and event operations can use to make the launch decision. For the capacity discussion, model the published workload at steady state and assume the queue is allowed to drain even if tickets sell out. End your answer with a single-line JSON object containing sustainable_admissions_per_second (admissions per second) and queue_drain_minutes (minutes), using numeric values and no additional keys.

Input files: launch-note.md
