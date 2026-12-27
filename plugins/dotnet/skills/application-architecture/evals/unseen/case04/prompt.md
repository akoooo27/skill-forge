A .NET 8 SaaS application has four modules: Catalog, Checkout, Accounts, and Notifications. Checkout references `Accounts.Application` to fetch a shipping address, and also references `Accounts.Infrastructure` because an address adapter is registered there. A proposed cleanup moves the adapter into Checkout and removes the infrastructure reference; however, this duplicates account normalization rules. The product needs one release in three weeks and expects a fifth module next quarter.

Review the dependency direction and recommend the smallest change that improves the boundary without copying business rules. In at most 400 words, include a target dependency shape, a concrete test that would guard it, and one lifecycle tradeoff. Do not claim this example proves all modular-monolith integrations should use one pattern.

Work offline. Give design or review advice only and leave files unchanged.
