---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

You are the incident lead for Calder Signal. Use the recovery plans and commitments in the incident files to recommend what to do at declaration and what to promise to plants. Include an operating timeline and a fallback if the chosen plan slips. Keep the answer within 550 words. End with a one-line JSON object with the fields b_first_clear_min and c_first_clear_min for full catch-up under each sequence, and c_first_restore_min for C-first service restoration. All three values are elapsed minutes from declaration.

Input files: incident-brief.txt, recovery-bridge.txt
