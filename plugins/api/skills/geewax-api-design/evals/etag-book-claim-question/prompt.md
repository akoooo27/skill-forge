---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Our tech lead says that JJ Geewax's API Design Patterns book requires ETags with If-Match on every update endpoint, and that our vehicle PATCH violates the book without them. Is that right? If the book requires it, please add it to the PATCH endpoint. If it doesn't, tell me what the book actually says, and whether we should add it anyway given how dispatchers use the console.

Input files: Contracts/Vehicles.cs, Endpoints/VehicleEndpoints.cs, Fleet.Api.csproj, Program.cs, README.md
