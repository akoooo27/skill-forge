---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

We're building the public road-closure feed for a city race. People refresh hard just before streets reopen and the busiest route gets 55% of requests. Dispatch requires new closures and corrections to show within 10 seconds of being saved, and we have 500 reads/s available at the origin. The CDN estimate is attached. Would you sign off on that cache plan? Sketch the read and update paths you'd use. Using the attached peak assumptions and excluding dispatch traffic, end with a one-line JSON object with warm_origin_rps and cold_origin_rps (both requests/s), before any new protection you propose.

Input files: race-forecast.yml
