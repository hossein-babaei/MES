using System.Collections.Generic;

namespace MES.Application.Library.Extensions
{
    public static class AutoCompleteQueryBuilder
    {
        public static string Build(string table, string keyword, string orderColumn, List<string> properties)
        {
            string query = $"SELECT * FROM {table} WHERE";

            for (int i = 0; i < properties.Count; i++)
                if (i == 0)
                    query += $" {properties[i]} LIKE '%{keyword}%'";
                else
                    query += $" OR {properties[i]} LIKE '%{keyword}%'";

            return query += $" ORDER BY {orderColumn} DESC";
        }
    }
}
