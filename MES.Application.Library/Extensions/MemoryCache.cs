using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;

namespace MES.Application.Library.Extensions
{
    public static class MemoryCache
    {
        public static List<ICacheEntry> CacheEntries(this IMemoryCache memoryCache)
        {
            // Get the empty definition for the EntriesCollection
            var cacheEntriesCollectionDefinition = typeof(MemoryCache).GetProperty("EntriesCollection", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Populate the definition with your IMemoryCache instance.  
            // It needs to be cast as a dynamic, otherwise you can't
            // loop through it due to it being a collection of objects.
            var cacheEntriesCollection = cacheEntriesCollectionDefinition.GetValue(memoryCache) as dynamic;

            // Define a new list we'll be adding the cache entries too
            List<ICacheEntry> cacheCollectionValues = new();

            foreach (var cacheItem in cacheEntriesCollection)
            {
                // Get the "Value" from the key/value pair which contains the cache entry   
                ICacheEntry cacheItemValue = cacheItem.GetType().GetProperty("Value").GetValue(cacheItem, null);

                // Add the cache entry to the list
                cacheCollectionValues.Add(cacheItemValue);
            }

            return cacheCollectionValues;
        }
    }
}
