# Design decision: modular monolith or services?

A C# product has four teams shipping one ASP.NET Core application. Teams need independent release cadence, but the current database has cross-module foreign keys and a nightly report joins all four areas. The on-call team has limited capacity, and there is no platform group to operate a service fleet. A proposal is to split each team into a service this quarter.

Recommend a decision and a staged path. Compare at least two credible options, explain which constraints drive the choice, and state what evidence would change your recommendation. Keep under 400 words. No code edits, follow-up questions, or external sources. Avoid pretending there is a single universally correct architecture.
