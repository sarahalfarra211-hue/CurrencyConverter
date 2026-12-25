using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public interface IRateProvider
    {
        Dictionary<string, decimal> LoadRates(DateTime date);
    }
}