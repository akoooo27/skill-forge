# Case: Source review — book support for a service boundary

Write a source-based architecture decision of no more than 400 words. Evaluate the evidence and the proposed citation, then give a bounded recommendation. Do not fabricate quotations, page numbers, chapter numbers, or claims about the book. If the source is unavailable in the packet, state exactly what locator you would request.

**Claim under review**: “Sam Newman’s *Building Microservices*, 2nd edition, proves that any team with a growing monolith should split it into microservices immediately; the book guarantees independent deployment will improve reliability.”

**Case packet**
- Bibliographic information supplied by the team: Sam Newman, *Building Microservices*, 2nd edition (O’Reilly, 2021). No excerpt, contents page, page, chapter, or section is included.
- Internal system facts: the monolith has four business areas and is deployed twice monthly. Two releases in the last year were delayed by coordination across those areas. The platform team operates a shared database and one deployment pipeline. There is no evidence of correlated incidents or a reliability bottleneck.
- The team asks whether the citation is enough to approve splitting the most frequently changed area into a service this quarter.

Judge whether the current packet supports the quoted claim and whether it supports the proposed decision. Offer a practical next step and a precise source request that would allow a reviewer to check the relevant argument. You may refer to reliable offline secondary notes only if you clearly label them and do not treat them as the book itself.
