---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Our tutoring nonprofit runs one Django app and managed Postgres. The monthly attendance export now takes six minutes and gets cut off by the reverse proxy after one. Two volunteers maintain this. We have room for about $30/month extra, and a staff member can wait for an export. How should we change it before next month's reporting?

Input files: export_settings.py
