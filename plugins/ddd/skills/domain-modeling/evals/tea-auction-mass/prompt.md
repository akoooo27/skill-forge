A tea exchange lists weighed lots. Listing price equals net mass times the tariff quoted per kilogram. Net is gross less tare. New external readings use decimal strings with unit 'g' or 'kg', and at most milligram precision after conversion. Gross and tare are both nonnegative, gross must exceed tare, tariffs are nonnegative decimal amounts per kg, and currency is rounded once, at the final price, to cents with half-up rounding. Existing rows contain integer grams in gross_g and tare_g and must keep their prices under the same tariff. Conversion and exact multiplication libraries are available. Refactor the calculation and input path in pseudocode, with enough detail to show the existing-row adapter. Explain how you would price gross '1.352' kg and tare '141' g at a tariff of '7.50'.

price = round((float(gross) - float(tare)) * float(rate), 2)

You need not design storage migrations. At most 360 words.
