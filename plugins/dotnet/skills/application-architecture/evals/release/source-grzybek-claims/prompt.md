# Case: Source review — competing claims about a modular monolith

Write a source-based architecture review of no more than 400 words. Decide which claims are supported by the evidence below, distinguish source evidence from your own recommendation, and state what locator or artifact you would request if the evidence is insufficient. Do not invent quotations, page numbers, or repository paths.

**Question**: Does the Grzybek Modular Monolith with DDD example demonstrate that a modular monolith requires one database schema per module, and does it establish that asynchronous integration is always preferred between modules?

**Case packet**
1. A supplied offline secondary note, labeled “summary of Grzybek’s example; not a quotation,” says: “The sample is organized into business modules; each module has its own schema in a shared relational database. The example includes module APIs and integration mechanisms.” It gives no URL, revision, file name, or section.
2. A supplied review comment says: “Because the sample has per-module schemas, that is a mandatory DDD rule. Its event-based examples prove synchronous calls are architecturally wrong.” No supporting locator is attached.
3. The current service has three modules, one database, one schema, and a documented API between modules. The team is considering schemas per module. No data on query patterns, operational burden, or migration risk is provided.

Assess the two claims separately. Give a decision useful to this team while preserving the distinction between what this example shows and what architecture principles require. Mention the exact source material you would ask for to strengthen attribution.
