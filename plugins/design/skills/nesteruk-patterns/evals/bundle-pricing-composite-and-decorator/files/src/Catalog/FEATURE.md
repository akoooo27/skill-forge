# Feature: bundles and gift wrap (ticket CAT-212)

1. **Bundles.** Merchandisers create bundles such as "Starter kit" (a tent, a stove and a "Cooking set").
   A bundle can contain products and other bundles, nested to any depth. A bundle's price is the sum of
   the prices of everything in it, minus the bundle's own discount percentage (each bundle has its own,
   applied to that bundle's contents only).
2. **Gift wrap.** At checkout a customer can gift-wrap any cart item, product or bundle, for a flat 4.99.
   A gift-wrapped item can also carry a gift message, which appears on the receipt.
3. The cart must accept products and bundles alike, and the receipt lists every cart line.

Prices are in one currency; round only the final cart total, to 2 decimals, half away from zero.
