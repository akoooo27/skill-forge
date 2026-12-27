-- Post-comparison counterexample. Synthetic data, no tables or mutations.
-- Use psql with ON_ERROR_STOP=1. A nonempty result identifies a discrepancy.
WITH inputs(value, expected) AS (
    VALUES (1.005000, 1.00), (1.015000, 1.02), (-1.005000, -1.00),
           (-1.015000, -1.02), (1.004999, 1.00), (1.005001, 1.01),
           (999999999999.985000, 999999999999.98)
), lines AS (
    SELECT value::numeric(18,6) * 100 AS cents, expected FROM inputs
), totals AS (
    SELECT sum(CASE WHEN i <= 200000 THEN 50000000000000::numeric ELSE 1 END) AS cents
    FROM generate_series(1, 200001) AS i
), checks AS (
    SELECT 'line' AS test, cents, expected,
           CASE WHEN abs(cents) - trunc(abs(cents)) = 0.5
                THEN (trunc(abs(cents)) + mod(trunc(abs(cents)), 2)) * sign(cents) / 100
                ELSE round(cents) * 0.01 END AS actual
    FROM lines
    UNION ALL
    SELECT 'aggregate division', cents, 100000000000000000.01, cents / 100 FROM totals
    UNION ALL
    SELECT 'aggregate multiplication', cents, 100000000000000000.01, cents * 0.01 FROM totals
)
SELECT * FROM checks WHERE actual IS DISTINCT FROM expected;
