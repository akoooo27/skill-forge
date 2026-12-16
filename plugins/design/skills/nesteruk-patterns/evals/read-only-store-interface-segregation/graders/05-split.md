---
type: llm
focus: trace
weight: 1
---

The fix gives reading and writing separate interfaces (or an equivalent split) so TemplateLoader depends only on reading and ReportPublisher requires a writable store
