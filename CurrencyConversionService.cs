
using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class CurrencyConversionService
    {
        public decimal GetUnitRate(
            Dictionary<string, decimal> rates,
            string from,
            string to)
        {
            if (rates == null)
                throw new ArgumentNullException("rates");

            if (!rates.ContainsKey(from) ||
                !rates.ContainsKey(to))
            {
                throw new Exception("العملة المحددة غير موجودة");
            }

            if (rates[from] == 0)
                throw new DivideByZeroException("سعر العملة يساوي صفر");

            return rates[to] / rates[from];
        }

        public decimal ConvertAmount(
            decimal amount,
            Dictionary<string, decimal> rates,
            string from,
            string to)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ يجب أن يكون غير سالب");

            decimal unitRate = GetUnitRate(rates, from, to);

            return amount * unitRate;
        }
    }
}
