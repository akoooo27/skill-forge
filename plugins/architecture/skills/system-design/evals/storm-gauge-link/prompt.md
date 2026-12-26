---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Design the first production version of Marrow County's stormwater telemetry service. Recommend how it should collect readings, notify the duty operator and recover after impaired connectivity. Explain what operators can safely infer from the console and what you would verify before replacing the pilot. You have up to 550 words and can use the supplied files. Do not use the web or ask follow-up questions. End with a one-line JSON object containing numeric values for storm_ingress in bytes per second, storm_backlog in bytes and recovery_seconds in seconds. For these three checks, use the connected storm and recovery scenario from the link worksheet and ignore control traffic.

Input files: brief.txt, link-worksheet.txt
