# Review: order and inventory boundary

You are reviewing an early .NET 8 modular monolith for an equipment rental company. Advise the team in **400 words or fewer**. Identify the most consequential architecture risks in the supplied files, explain the concrete failure mode, and give a small sequence of changes that preserves a single deployable application. Do not edit files or propose a rewrite. Distinguish a boundary issue from a style preference; call out any useful existing choice as well.

Assume PostgreSQL, two application instances, and that checkout and inventory updates must not oversell stock. A checkout request may be retried after a timeout. No external broker is currently deployed.

The files are excerpts of a working application. Assume the omitted imports, packages, host setup and supporting declarations are present. Review the shown path offline without building it. The omitted model configuration maps the order fields, order ID and stock SKU correctly. There is no outer transaction, hidden concurrency token or reservation table.
