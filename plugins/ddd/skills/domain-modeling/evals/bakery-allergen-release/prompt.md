A wholesale bakery replaced a paper dispatch check with this function, still called by the dispatcher screen and label printer:

def can_dispatch(batch, order):
    if batch.hold and not order.expedited:
        return False
    return order.sku == batch.sku and (batch.sanitized or order.expedited)

The original expedited rule only moved orders up the dispatch queue. Any active batch hold blocks shipment. Batches made immediately after an allergen changeover also require a sanitation sign-off for that changeover. Batches made without a changeover do not need a sign-off. The old sanitized flag was copied from the line when the batch was created, and neither a true nor a false flag identifies the changeover or proves a sign-off. There are paper records for some batches already in storage. The label printer prints a 'ready for dispatch' mark only when this function returns true. In at most 360 words, propose a refactor with pseudocode for the dispatch decision. Address where expedition belongs, which evidence a batch needs and how to handle old stock, what both callers should see, and a focused set of before-and-after checks.
