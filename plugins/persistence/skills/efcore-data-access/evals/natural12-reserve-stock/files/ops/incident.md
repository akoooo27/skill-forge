Two HTTP requests for tenant 8, warehouse 51, SKU 109 and quantity 1 used distinct request IDs.
Two scoped contexts each read Available=1. Each SaveChanges committed. Both traces include
UPDATE stock SET "Available"=0 WHERE "TenantId"=8 AND "WarehouseId"=51 AND "SkuId"=109.
Both recorded one matched row and both returned Accepted. The final balance was 0 with two
new reservation rows. This service uses the default Read Committed isolation and has no token.

A successful client request ID can be replayed at any time. The same payload must return
Accepted, even if the stock is now depleted. A different payload with the same tenant and ID
must conflict. An OutOfStock response is not recorded and may be retried after replenishment.
Tenant IDs come from authentication and requests use independent scoped contexts.
