---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Rook Harbor wants to launch a worldwide puzzle season without changing how existing regional seasons finish. Design the evolution from the current leaderboard, cover both scoring examples, and explain the smallest cutover that still leaves room for a safe rollback. Size the proposed history replay and use it to decide what is feasible in the six-hour window. Report current_replay_hours in hours and required_total_ingest_per_second in events/s in a final one-line JSON object.

Input files: season-rules.txt, cutover.txt
