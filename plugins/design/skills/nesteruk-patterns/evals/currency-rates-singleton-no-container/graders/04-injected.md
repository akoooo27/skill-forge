---
type: llm
focus: trace
weight: 1
---

InvoiceService and QuoteService receive their CurrencyRates (or an interface over it) through their constructors instead of creating or fetching it themselves
