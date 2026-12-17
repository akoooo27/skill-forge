# Catalog API

Partner API for merchants' storefront integrators (about 30 partners). v1 goes live next week; after
that the contract must stay compatible.

## Partner guide (excerpt)

- **Listing products.** Call `GET /v1/products?pageSize=50&offset=0`. To read the whole catalog, keep
  calling with `offset` set to the `nextOffset` you received until a page comes back with fewer than
  `pageSize` items.
- **Filtering.** `filter` takes an expression such as `status = "published" AND price < 20`.
- **Creating products.** Send a unique `requestId` with every create. If your call times out, retry
  with the same `requestId` and you'll get the original result instead of a duplicate product.
- **Publishing and archiving.** `GET /v1/products/{productId}:publish` makes a product visible in
  storefronts; `POST /v1/products/{productId}:archive` hides it.
