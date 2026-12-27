Review this method in a community seed library. A hold is for sealed packets of one variety at one branch. Stock counts physical packets on hand, including packets promised through holds. A partial pickup reduces physical stock by what was picked up and leaves the remaining packets promised under the same hold. Cancelling releases only the outstanding promise. Commands target a single variety at a single branch, and execution is serialized. All quantity inputs must be positive integers.

    def place_hold(item, hold_id, qty):
        if qty > item.on_hand:
            raise Unavailable()
        item.on_hand -= qty
        item.holds[hold_id] = qty

    def collect(item, hold_id, qty):
        item.on_hand -= qty
        del item.holds[hold_id]

    def cancel(item, hold_id):
        item.on_hand += item.holds.pop(hold_id)

A second place_hold with the same ID must be rejected. Identify the broken behaviors and sketch corrected transitions or pseudocode. Answer in at most 360 words.
