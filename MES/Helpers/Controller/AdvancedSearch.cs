using System;
using System.Web;

namespace Helpers.Controller
{
    public static class AdvancedSearch
    {

        public static string MakeQuery(string query, string[] input, string tableName)
        {
            foreach (var item in input)
            {
                string decodedItem = HttpUtility.UrlDecode(item);
                var itemArray = decodedItem.Split('&');

                string glue = itemArray[0].Split('=')[1];
                string columnType = itemArray[1].Split('=')[1];
                string columnRelType = itemArray[2].Split('=')[1];
                string tableColumn = itemArray[3].Split('=')[1];
                int status = Convert.ToInt32(itemArray[4].Split('=')[1]);
                string type = itemArray[5].Split('=')[1];


                if (!item.Equals(input[0]))
                    query += $" {glue} ";


                string keyword = "";
                bool ignoreFollowing = false;
                if (columnType.Equals("DateTime"))
                {
                    string year = itemArray[6].Split('=')[1];
                    string month = itemArray[7].Split('=')[1];
                    string day = itemArray[8].Split('=')[1];

                    if (month == "0")
                    {
                        ignoreFollowing = true;

                        var startDate = DateTime.Parse($"{year}/1/1");
                        var endDate = new DateTime();
                        var endDay = "30";
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                endDate = DateTime.Parse($"{year}/12/{endDay}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                endDay = (Convert.ToInt32(endDay) - 1).ToString();
                            }

                        if (status == 0)
                            query += $"(not ({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' and {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}'))";
                        else
                            query += $"({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' and {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}')";
                    }
                    else if(month != "0" && day == "0")
                    {
                        ignoreFollowing = true;
                        var startDate = DateTime.Parse($"{year}/{month}/1");
                        var endDate = new DateTime();
                        var endDay = "31";
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                endDate = DateTime.Parse($"{year}/{month}/{endDay}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                endDay = (Convert.ToInt32(endDay) - 1).ToString();
                            }

                        if (status == 0)
                            query += $"(not ({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' and {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}'))";
                        else
                            query += $"({tableColumn}>='{startDate.Year}-{startDate.Month}-{startDate.Day}' and {tableColumn}<='{endDate.Year}-{endDate.Month}-{endDate.Day}')";
                    }
                    else
                    {
                        var date = new DateTime();
                        bool isValid = false;
                        while (!isValid)
                            try
                            {
                                date = DateTime.Parse($"{year}/{month}/{day}");
                                isValid = true;
                            }
                            catch (FormatException)
                            {
                                day = (Convert.ToInt32(day) - 1).ToString();
                            }
                        keyword = $"{date.Year}-{date.Month}-{date.Day}";
                    }
                }
                else
                    keyword = itemArray[6].Split('=')[1];

                if (!ignoreFollowing)
                {
                    if (columnRelType.Equals("Many"))
                    {
                        var relatedTable = columnType.Replace("ICollection<", "").Replace("List<", "").Replace(">", "");

                        string subQuery = "";
                        var values = keyword.Split("||", StringSplitOptions.RemoveEmptyEntries);

                        if (values.Length == 1)
                            subQuery += $"({MakeDecision(status, type, "Id", values[0])})";
                        else
                        {
                            for (int i = 0; i < values.Length; i++)
                            {
                                if (i == values.Length - 1)
                                    subQuery += $"{MakeDecision(status, type, "Id", values[i])})";
                                else if (i == 0)
                                    subQuery += $"({MakeDecision(status, type, "Id", values[i])} or ";
                                else
                                    subQuery += $"{MakeDecision(status, type, "Id", values[i])} or ";
                            }
                        }
                            

                        query += $"{tableName} in (select {relatedTable}.{} from {relatedTable} where ({subQuery}))";

                        ignoreFollowing = true;
                    }

                    if (!ignoreFollowing)
                        query += MakeDecision(status, type, tableColumn, keyword);

                }
            }
            return query;
        }

        private static string MakeDecision(int status, string type, string tableColumn, string keyword)
        {
            string query = "";

            if (status == 0)
            {
                query += type switch
                {
                    "%a%" => $"{tableColumn} not like N'%{keyword}%'",
                    "a%" => $"{tableColumn} not like N'{keyword}%'",
                    "%a" => $"{tableColumn} not like N'%{keyword}'",
                    "=" => $"{tableColumn}!='{keyword}'",
                    ">" => $"not {tableColumn}>'{keyword}'",
                    "<" => $"not {tableColumn}<'{keyword}'",
                    ">=" => $"not {tableColumn}>='{keyword}'",
                    "<=" => $"not {tableColumn}<='{keyword}'",
                    _ => $"{tableColumn} not like N'%{keyword}%'",
                };
            }
            else
            {
                query += type switch
                {
                    "%a%" => $"{tableColumn} like N'%{keyword}%'",
                    "a%" => $"{tableColumn} like N'{keyword}%'",
                    "%a" => $"{tableColumn} like N'%{keyword}'",
                    "=" => $"{tableColumn}='{keyword}'",
                    ">" => $"{tableColumn}>'{keyword}'",
                    "<" => $"{tableColumn}<'{keyword}'",
                    ">=" => $"{tableColumn}>='{keyword}'",
                    "<=" => $"{tableColumn}<='{keyword}'",
                    _ => $"{tableColumn} like N'%{keyword}%'",
                };
            }

            return query;
        }
    }
}
