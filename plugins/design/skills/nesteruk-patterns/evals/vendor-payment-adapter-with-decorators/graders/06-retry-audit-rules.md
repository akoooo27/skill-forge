---
type: llm
focus: trace
weight: 1
---

The retry logic makes at most 3 attempts in total, retries only on AcmeTransientException, and every attempt (not only the final one) is recorded in IAuditLog
