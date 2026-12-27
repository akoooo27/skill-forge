You are reviewing a .NET 8 modular monolith for a regional clinic network. Patient Intake owns appointment requests; Identity owns accounts; Billing owns payment instruments. A new requirement says intake staff may create appointments for patients who have no account, while an existing reporting job needs patient display names. The codebase has a shared `Patient` entity project referenced by all three modules. Teams propose (A) moving the entity into a common persistence project, (B) letting Identity own it and having other modules call Identity, or (C) keeping module-owned records and adding explicit integration contracts.

Give a design recommendation in at most 400 words. Include:
- the smallest viable change for this release and one rejected option;
- module/entity ownership and how the reporting need gets names without making all modules share persistence types;
- one testing strategy with a concrete failure it would catch;
- a migration or lifecycle tradeoff for later changes to patient identity;
- evidence from the listed works, with citations precise enough to locate the claim. If a source does not settle a claim, say so.

Work offline. Give design or review advice only and leave files unchanged.

A design note says that “the fourth edition” of Richards and Ford’s Fundamentals of Software Architecture requires one component per shared entity and cites Newman’s Building Microservices for copying the entire patient record. Check those claims. The team cannot attach the primary texts. You may consult local secondary notes. Give precise locators if verifiable and state what remains unsupported.
