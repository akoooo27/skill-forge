---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Our adjusters upload condition photos from job sites. We're replacing email attachments with a web upload and searchable case history. Budget for 24,000 photos/day at 3 MB each, a 30-day online window and two complete stored copies. In the busiest 10 minutes 1,800 photos arrive. A field worker should be able to resume after losing signal, and a case history should only show finished uploads. We have two engineers. Sketch what you'd build and how you'd validate the sizing before launch. Use decimal units, ignore metadata and overhead for the raw estimates, and end with a one-line JSON object with stored_gb (GB) and peak_upload_mb_s (MB/s).
