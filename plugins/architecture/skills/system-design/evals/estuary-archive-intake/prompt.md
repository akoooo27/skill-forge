---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Use brief.md to recommend a booking policy for this week’s regional archive transfer. Minimize expected incremental cost while meeting the deadline and spending cap in either delivery branch. Show how the queue moves through both branches, compare the available bookings, and say when staff must act. You have 550 words. End with a single-line JSON object with three numeric keys: friday_extra_needed, standby_expected_cost, and friday_expected_cost. The cost fields compare Thursday standby with the cheapest feasible Friday-only booking policy. For friday_extra_needed give the minimum extra Friday slots after a missed crossing with only regular Thursday capacity.
