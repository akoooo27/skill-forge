-- PostgreSQL 16, current schema
CREATE INDEX ix_payout_merchant_completion
  ON payout ("MerchantId", "CompletedAtUtc" DESC, "Id" DESC);
CREATE INDEX ix_delivery_attempt_success
  ON delivery_attempt ("PayoutId") WHERE "Succeeded";
