
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public class CurrencyRateService : IRateProvider
    {
        public Dictionary<string, decimal> LoadRates(DateTime date)
        {
            string fileName = date.ToString(
    "yyyy-MM-dd",
    System.Globalization.CultureInfo.InvariantCulture
) + ".json";

            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                fileName
            );

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "ملف أسعار العملات غير موجود: " + fileName
                );
            }

            string json = File.ReadAllText(filePath);

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            Dictionary<string, object> data =
                serializer.Deserialize<Dictionary<string, object>>(json);

            Dictionary<string, object> ratesData =
                data["rates"] as Dictionary<string, object>;

            Dictionary<string, decimal> rates =
                new Dictionary<string, decimal>();

            foreach (KeyValuePair<string, object> item in ratesData)
            {
                rates[item.Key] = Convert.ToDecimal(item.Value);
            }

            return rates;
        }
    }
}
