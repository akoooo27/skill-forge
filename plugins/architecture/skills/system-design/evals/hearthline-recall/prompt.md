---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Design the packing, release, and recall workflow for Hearthline's prepared-meal network. Give the safety invariant, explain what a site can do during a disconnect, and show what each role knows when a supplier issues a recall. Address the two sites in the example, donor collection delays, and the approval needed to operate this way. Evaluate the central replay budget and archive footprint. Report minimum_replay_events_per_second in events/s and annual_event_archive_gib in GiB in a final one-line JSON object.

Input files: operating-brief.txt, replay-budget.txt
