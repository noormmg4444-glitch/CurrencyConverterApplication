using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;

namespace CurrencyConverterApplication
{
    internal static class AutoRatesLoader
    {
        public static int Load()
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Data");

            if (!Directory.Exists(folder))
            {
                return 0;
            }

            int loadedDays = 0;

            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try
                {
                    JObject json = JObject.Parse(File.ReadAllText(file));

                    DateTime date;

                    if (!DateTime.TryParseExact(
                        (string)json["date"],
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out date))
                    {
                        continue;
                    }

                    if ((string)json["base"] != "USD")
                    {
                        continue;
                    }

                    JObject ratesObject = json["rates"] as JObject;

                    if (ratesObject == null)
                    {
                        continue;
                    }

                    Dictionary<string, decimal> rates =
                        new Dictionary<string, decimal>();

                    bool valid = true;

                    foreach (var item in ratesObject.Properties())
                    {
                        decimal rate;

                        if (!decimal.TryParse(
                            item.Value.ToString(),
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out rate) || rate <= 0)
                        {
                            valid = false;
                            break;
                        }

                        rates[item.Name] = rate;
                    }

                    if (!valid || rates.Count != 11 ||
                        !rates.ContainsKey("USD") || rates["USD"] != 1m)
                    {
                        continue;
                    }

                    CurrencyDataStore.SaveRates(date, rates);
                    loadedDays++;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "تعذر قراءة الملف: " +
                        Path.GetFileName(file) + "\n" + ex.Message);
                }
            }

            return loadedDays;
        }
    }
}