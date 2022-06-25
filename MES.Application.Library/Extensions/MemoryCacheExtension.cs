using Microsoft.Extensions.Caching.Memory;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace MES.Application.Library.Extensions
{
    public static class MemoryCacheExtenstion
    {
        public static List<string> CacheKeys(this IMemoryCache memoryCache)
        {
            var items = new List<string>();

            if (((MemoryCache)memoryCache).Count > 0)
            {
                var field = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);
                var collection = field.GetValue(memoryCache) as ICollection;
                if (collection != null)
                    foreach (var item in collection)
                    {
                        var methodInfo = item.GetType().GetProperty("Key");
                        var val = methodInfo.GetValue(item);
                        items.Add(val.ToString());
                    }
            }

            return items;
        }


        public static List<string> CacheKeys(this IMemoryCache memoryCache, string keyToSearch)
        {
            var items = new List<string>();

            if (((MemoryCache)memoryCache).Count > 0)
            {
                var field = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);
                var collection = field.GetValue(memoryCache) as ICollection;
                if (collection != null)
                    foreach (var item in collection)
                    {
                        var methodInfo = item.GetType().GetProperty("Key");
                        var val = methodInfo.GetValue(item).ToString();

                        if (val.Contains(keyToSearch))
                            items.Add(val);
                    }
            }

            return items;
        }

        public static List<ICacheEntry> CacheEntries(this IMemoryCache memoryCache)
        {
            // Define a new list we'll be adding the cache entries too
            List<ICacheEntry> cacheCollectionValues = new();

            if (((MemoryCache)memoryCache).Count > 0)
            {
                // Get the empty definition for the EntriesCollection
                var cacheEntriesCollectionDefinition = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);

                // Populate the definition with your IMemoryCache instance.  
                // It needs to be cast as a dynamic, otherwise you can't
                // loop through it due to it being a collection of objects.
                var cacheEntriesCollection = cacheEntriesCollectionDefinition.GetValue(memoryCache) as dynamic;

                foreach (var cacheItem in cacheEntriesCollection)
                {
                    // Get the "Value" from the key/value pair which contains the cache entry   
                    ICacheEntry cacheItemValue = cacheItem.GetType().GetProperty("Value").GetValue(cacheItem, null);

                    // Add the cache entry to the list
                    cacheCollectionValues.Add(cacheItemValue);
                }

            }
            return cacheCollectionValues;
        }
    }
}
