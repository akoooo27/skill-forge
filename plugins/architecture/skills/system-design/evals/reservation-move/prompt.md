---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

You own the decision on whether and how to move the live reservation database by the committed deadline. Recommend an executable plan and explain what evidence would let you authorize the switch. Address production write paths, validation, the final cutover, and recovery if the target has already accepted writes. Use only the supplied material and keep the response within 550 words. End with a one-line JSON object using these exact keys, replacing each unit label with a numeric value. For the serial plan, assume ideal delivery and measure catch-up to the moving source head before validation or fencing.
{"serial_copy_hours":"hours","serial_backlog_at_copy_end_million_events":"million events","serial_copy_and_catchup_hours":"hours","overlap_copy_hours":"hours"}

Input files: release-brief.txt, storage-and-writers.txt, capacity.txt, draft-plan.txt
