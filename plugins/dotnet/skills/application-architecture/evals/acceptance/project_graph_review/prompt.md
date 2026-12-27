# Review: project graph and build exception

Review the project graph and build files against the local rules. Decide which dependency is an architectural violation, whether the stated exception covers any edge, and what evidence or change you would request. Keep the answer under 400 words. Do not edit files or consult external sources.

Local rules: `Domain` must not depend on `Web` or `Infrastructure`. `Infrastructure` may reference `Domain`. `Web` may reference `Application`. A narrowly scoped tooling project may reference `Infrastructure` only to run design-time migrations; it must not be referenced by production projects. A project reference added conditionally is still a project dependency when the condition is true. Runtime-only assembly loading is not proven by a project reference graph alone.

The project excerpts here can be evaluated with MSBuild. Compare Debug and Release.


The team says the target file is “just a build check” and therefore cannot affect the graph. It also says a separate `MigrationRunner` project, referenced only by a developer command, uses `Infrastructure` for design-time migrations. Assess both statements.
