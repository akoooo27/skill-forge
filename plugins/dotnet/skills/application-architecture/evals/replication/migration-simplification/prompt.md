# Reduce the module scaffolding

An internal .NET application has 12 modules. Each module has a controller, command handler, repository interface, repository implementation, mapping profile, and one database context. Most operations are simple CRUD and change together in one release. Two modules contain complex approval rules and need strong write invariants. The team has six engineers and spends more time maintaining duplicate plumbing than changing behavior.

Propose a migration toward a simpler architecture. Separate what should be consolidated from what should retain stronger boundaries, describe a small first step and a check for accidental regression, and state one tradeoff. Consider read paths and complex writes. Keep under 250 words; several answers can be sound.
