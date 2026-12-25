
using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public static class FavoriteManager
    {
        
        private static List<Tuple<string, string>> favorites =
            new List<Tuple<string, string>>();

        
        public static List<Tuple<string, string>> GetFavorites()
        {
            return new List<Tuple<string, string>>(favorites);
        }

        
        public static bool AddFavorite(string from, string to)
        {
            foreach (Tuple<string, string> item in favorites)
            {
                if (item.Item1 == from && item.Item2 == to)
                {
                    return false;
                }
            }

            favorites.Add(Tuple.Create(from, to));
            return true;
        }

        
        public static bool RemoveFavorite(string from, string to)
        {
            return favorites.Remove(Tuple.Create(from, to));
        }

        
        public static void ClearFavorites()
        {
            favorites.Clear();
        }
    }
}
