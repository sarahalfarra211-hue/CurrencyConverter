
using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class CachedRateProvider : IRateProvider
    {
        private IRateProvider provider;

        private Dictionary<DateTime, Dictionary<string, decimal>> cache =
            new Dictionary<DateTime, Dictionary<string, decimal>>();

        public CachedRateProvider(IRateProvider provider)
        {
            this.provider = provider;
        }

        public Dictionary<string, decimal> LoadRates(DateTime date)
        {
            date = date.Date;

            if (cache.ContainsKey(date))
            {
                return new Dictionary<string, decimal>(cache[date]);
            }

            Dictionary<string, decimal> rates =
                provider.LoadRates(date);

            cache.Add(date, new Dictionary<string, decimal>(rates));

            return new Dictionary<string, decimal>(rates);
        }
    }
}
