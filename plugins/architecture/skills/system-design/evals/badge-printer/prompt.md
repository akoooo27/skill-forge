---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

A trade show wants a badge printed automatically when a check-in message arrives. Redeliveries happen. Some printers physically print a badge and then time out before the worker gets their reply. The venue has never documented whether the printer accepts a job token or exposes durable job status. What should we promise the organizer, and what flow should we ship?
