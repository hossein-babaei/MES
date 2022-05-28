using System.Text.RegularExpressions;

namespace MES.Application.Library.Helpers
{
    public static class ConnectionStringValidator
    {
        public static bool Sql(string connectionString)
        {
            if (connectionString.StartsWith("Server=")
                && connectionString.IndexOf("Database=") > -1
                && (
                (connectionString.IndexOf("User Id=") > -1
                && connectionString.IndexOf("Password=") > -1)
                || 
                (connectionString.IndexOf("Trusted_Connection=") > -1)
                ))
                return true;

            return false;
        }

        public static bool Mongo(string connectionString)
        {
            var match = Regex.Match(connectionString, @"mongodb:\/\/(?:(?:[^:]+):(?:[^@]+)?@)?(?:(?:(?:[^\/]+)|(?:\/.+.sock?),?)+)(?:\/([^\/\.\ ""*<>:\|\?]*))?(?:\?(?:(.+=.+)&?)+)*/");
            return match.Success;
        }

        public static bool Excel(string connectionstring)
        {
            if (connectionstring.StartsWith("Excel File="))
                return true;

            return false;
        }
    }
}
