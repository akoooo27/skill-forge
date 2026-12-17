# LOG-77: Find and cancel shipments

The logistics gRPC API is used by our ops dashboard and by two carrier partners. The partners call the
HTTP/JSON endpoints (gRPC JSON transcoding) and upgrade on their own schedule.

1. Clients need to list shipments. We hold about 30 million shipments. Typical queries: by status, by
   carrier, and by creation date range (for example "DHL shipments created last week that are still
   CREATED").
2. A shipment that has not been picked up yet can be cancelled. Once it has been picked up, cancelling
   must fail with a clear error.

Please add these to the proto and stub them in the service.
