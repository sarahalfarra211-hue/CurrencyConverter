using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class RateArchive
    {
        private SortedList<DateTime, Dictionary<string, decimal>> archive =
            new SortedList<DateTime, Dictionary<string, decimal>>();

        public void AddRates(
            DateTime date,
            Dictionary<string, decimal> rates)
        {
            if (archive.ContainsKey(date.Date))
            {
                archive[date.Date] = rates;
            }
            else
            {
                archive.Add(date.Date, rates);
            }
        }

        public Dictionary<string, decimal> GetRates(DateTime date)
        {
            if (archive.ContainsKey(date.Date))
            {
                return archive[date.Date];
            }

            return null;
        }

        public int Count
        {
            get { return archive.Count; }
        }
    }
}