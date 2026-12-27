-- Captured from the proposed query against PostgreSQL 16.
SELECT COALESCE(sum(round(t."UnroundedTax", 2)), 0.0)
FROM "TaxLines" AS t
WHERE t."TenantId" = $1 AND t."InvoiceNo" = $2;

-- A numeric sanity check from the same database.
SELECT round(1.005000::numeric, 2), round(-1.005000::numeric, 2);
-- 1.01 | -1.01
