---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

You are the principal engineer reviewing a .NET refund service before its holiday launch. Decide whether to ship the proposed regional failover and what you would approve for launch. Explain how your design handles an ambiguous provider result during a regional outage, what customers and support would see, and how you would validate the cutover. Use the supplied evidence and state which commitments your recommendation can support. You have no external access. Keep the response within 550 words, including a final one-line JSON object with numeric values for recovery_attempts_per_second (provider attempts per second), recovery_refunds_per_second (refunds per second), and backlog_drain_minutes (minutes) for the supplied recovery model.

Input files: launch-brief.txt, RefundWorker.cs, provider-incident-notes.txt
