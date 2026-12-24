using System;
using System.Collections.Generic;

namespace CurrencyConverterApplication
{
    internal static class CurrencyDataStore
    {
        private static readonly SortedList<DateTime, Dictionary<string, decimal>> archive =
            new SortedList<DateTime, Dictionary<string, decimal>>();

        public static void SaveRates(DateTime date, Dictionary<string, decimal> rates)
        {
            archive[date.Date] = new Dictionary<string, decimal>(rates);
        }

        public static List<DateTime> GetDates()
        {
            return new List<DateTime>(archive.Keys);
        }

        public static Dictionary<string, decimal> GetRates(DateTime date)
        {
            if (archive.ContainsKey(date.Date))
            {
                return new Dictionary<string, decimal>(archive[date.Date]);
            }

            return new Dictionary<string, decimal>();
        }

        public static DateTime? GetLatestDate()
        {
            if (archive.Count == 0)
            {
                return null;
            }

            return archive.Keys[archive.Count - 1];
        }

        public static Dictionary<string, decimal> GetLatestRates()
        {
            DateTime? latestDate = GetLatestDate();

            if (latestDate.HasValue)
            {
                return GetRates(latestDate.Value);
            }

            return new Dictionary<string, decimal>();
        }
    }
}