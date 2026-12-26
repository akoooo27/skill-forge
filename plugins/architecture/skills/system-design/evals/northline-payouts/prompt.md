---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 300
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

You are the principal engineer on call for the payout incident described in the attached records. Decide what should happen to P-431, P-432, and their pending work now. Evaluate the messaging proposal, recommend a production design and rollout that would prevent a recurrence, and explain how staff should handle conflicting evidence and bring a case to closure if the provider never gives a definitive answer. Ground your decisions in the records and explain which guarantees your design can make when retries and operator actions overlap. Explain any assumptions about timing. You have all available evidence and no external access. Keep your response to 550 words.

Input files: provider.txt, worker.cs, incident.txt, operations.txt
