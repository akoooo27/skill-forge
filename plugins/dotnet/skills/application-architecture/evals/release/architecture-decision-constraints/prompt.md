# Case: Architecture decision — deployment boundary under constraints

Write an architecture decision of no more than 400 words. Recommend a direction, explain the tradeoffs against the alternatives, and list the smallest useful validation step. Do not invent team capacity or system guarantees.

**Product**: a .NET order platform has one codebase and deployable today. The team is considering extracting pricing into a service before a seasonal launch in 10 weeks.

**Evidence**
- Three developers understand pricing rules; two of them also own the only production deployment pipeline. A new hire can join in six weeks but has no service-operation experience.
- Pricing changes are currently deployed every two weeks. The seasonal launch needs two pricing-rule changes in the next month.
- Checkout must display a price and create an order from a consistent quoted price. Current DB transactions enforce this consistency. The planned service boundary would require a network call; no quote versioning, reservation, or failure policy has been designed.
- Pricing reads are 65% of database queries, but no measurement shows that they cause a customer-visible latency or scaling problem.
- A modular boundary inside the existing deployment can be introduced without changing the checkout transaction or production pipeline.

Choose among keeping the current structure, introducing a modular boundary in the existing deployment, or extracting a separate pricing service now. State what evidence could change your recommendation.
