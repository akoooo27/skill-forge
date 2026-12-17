# BILL-31: preview and send invoices

1. **Preview.** Before sending, finance staff want to see exactly what the customer will get: each line with
   its tax, the subtotal, the tax total and the grand total, formatted for the invoice's currency. Looking at a
   preview must not change the invoice.
2. **Send.** Email the invoice to the customer and mark it `sent`. A sent invoice can no longer be edited.

Last month a customer received the same invoice email three times after our client library retried a slow
request. That must not happen again.

Design and add the endpoints. Stub the email sending (an `IInvoiceMailer` already exists).
