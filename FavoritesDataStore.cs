using System;
using System.Collections.Generic;

namespace CurrencyConverterApplication
{
    internal static class FavoritesDataStore
    {
        private static readonly List<Tuple<string, string>> favorites =
            new List<Tuple<string, string>>();

        public static bool AddFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) ||
                string.IsNullOrWhiteSpace(toCurrency) ||
                fromCurrency == toCurrency)
            {
                return false;
            }

            foreach (Tuple<string, string> pair in favorites)
            {
                if (pair.Item1 == fromCurrency && pair.Item2 == toCurrency)
                {
                    return false;
                }
            }

            favorites.Add(Tuple.Create(fromCurrency, toCurrency));
            return true;
        }

        public static List<Tuple<string, string>> GetFavorites()
        {
            return new List<Tuple<string, string>>(favorites);
        }

        public static bool RemoveFavorite(string fromCurrency, string toCurrency)
        {
            for (int i = 0; i < favorites.Count; i++)
            {
                if (favorites[i].Item1 == fromCurrency &&
                    favorites[i].Item2 == toCurrency)
                {
                    favorites.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public static void ClearFavorites()
        {
            favorites.Clear();
        }
    }
}