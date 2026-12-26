---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Bash]
---

We're replacing hourly machine-monitoring exports with a write API. Users normally inspect one machine's last six hours, but our largest tenant has a fleet collector that reconnects after VPN drops and replays a batch. We promise a device retry is safe and keep the raw readings searchable for 21 days. Compare the tenant-keyed database proposal with a layout you'd be willing to own. For the steady workload estimate, use decimal units and ignore overhead and compression. End with a one-line JSON object with daily_raw_gb (GB/day), retained_raw_tb (TB), and largest_tenant_steady_rps (events/s).

Input files: ingest-profile.yml
