Fulmar feature ownership (approved 2026-03):
- Membership owns member status, renewal, and a 14-day post-expiry grace window. Only Membership may interpret the status fields.
- Shipping owns carrier serviceability and delivery-method selection.
- Checkout owns order orchestration and calls feature contracts; it must not query another feature's tables.
