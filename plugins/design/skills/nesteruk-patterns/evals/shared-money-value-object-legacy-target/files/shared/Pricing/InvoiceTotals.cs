using System;
using System.Collections.Generic;
using System.Linq;

namespace Pricing
{
    public static class InvoiceTotals
    {
        /// <summary>Total of the invoice lines. The invoice's currency is taken from the first line.</summary>
        public static (decimal Amount, string Currency) Total(IReadOnlyList<(decimal Amount, string Currency, int Quantity)> lines)
        {
            if (lines.Count == 0) throw new ArgumentException("An invoice needs at least one line.", nameof(lines));
            decimal sum = lines.Sum(l => l.Amount * l.Quantity);
            return (Math.Round(sum, 2, MidpointRounding.AwayFromZero), lines[0].Currency);
        }
    }
}
