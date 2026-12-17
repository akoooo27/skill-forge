---
type: llm
focus: trace
weight: 1
---

The recommended fix for the PUT problem is to use the existing PATCH endpoint (removing or not exposing the PUT), or to make PUT a true full replacement that carries every writable field
