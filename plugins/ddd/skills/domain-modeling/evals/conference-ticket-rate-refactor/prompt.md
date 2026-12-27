A conference organizer's receipt code began using today's prices to display past purchases. Three ticket tiers share the same fee formula. The tier determines the listed price for new purchases. Every existing order already has paid_cents, the actual captured amount, and tier, a receipt label. Existing amounts include discounts. The fee display on the new-purchase screen is 5% of the listed price, rounded down to whole cents, and added to that listed price. The receipt should show only the tier and the actual captured amount. Review and refactor the following. Provide revised pseudocode for new-purchase quotes and receipt display and one regression example. Stay within 360 words.

PRICES = {'Standard': 8000, 'Member': 6800, 'Student': 4000}

def total(tier):
    base = PRICES[tier]
    return base + base * 5 // 100

def receipt(order):
    return {'tier': order.tier, 'amount_cents': total(order.tier)}
