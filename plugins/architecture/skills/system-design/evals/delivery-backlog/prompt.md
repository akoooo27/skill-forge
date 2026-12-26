---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

The operations team wants more workers after yesterday's outbound work-order backlog. Review the incident snapshot and vendor terms. We need to keep accepting work orders, but during recovery some queued notifications are already obsolete. Tell us whether adding workers meets the 20-minute catch-up target and what you'd change first. Assuming the recovery row stays constant, every permitted call succeeds, every call delivers one queued item and no items are removed, end with a one-line JSON object with net_drain_rps (items/s) and drain_minutes (minutes) at the vendor limit.

Input files: incident.csv, vendor-terms.yml
