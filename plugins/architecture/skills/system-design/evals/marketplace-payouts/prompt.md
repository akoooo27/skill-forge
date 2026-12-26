---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

Our marketplace is adding weekly seller payouts. A seller can update their bank destination while a payout is pending. The payout provider says request keys are retained for 24 hours, but status can be delayed by up to two business days. Finance requires that a payout never be issued twice and wants failed payouts to make the balance available again. They'd also like everything to auto-resolve if possible. What design would you propose for a team of four?

Input files: provider-contract.md
