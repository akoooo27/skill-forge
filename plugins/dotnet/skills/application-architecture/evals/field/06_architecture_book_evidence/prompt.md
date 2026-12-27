An internal design note claims: “Building Microservices, 2nd edition, chapter 1 requires a hexagonal architecture with explicit inbound and outbound port interfaces, one .NET project per port, and a separate adapter package. Chapter 2 says services should be split whenever teams want independent deployments.”

Using only the evidence packet, assess which claims are supported, unsupported, or uncertain. Explain the difference between a useful architectural interpretation and something the book specifically requires. Recommend how the team should use the book in this decision, and identify any evidence needed before making stronger claims. Offline only; no browsing, edits, or follow-up questions.

Evidence packet
- Edition: Sam Newman, Building Microservices, 2nd edition.
- Chapter 1 locator: PDF page 20. The page briefly introduces the Hexagonal Architecture concept and discusses separating the implementation from its external interfaces.
- Chapter 2 locator: discussion of cohesion and coupling, including the idea that service boundaries should keep related behavior together and limit unnecessary dependencies.
- The packet contains no passage prescribing a ports taxonomy, .NET project layout, package boundary, or a rule to split a service solely to obtain independent deployment.
