using System;

namespace MES.Application.Library.Helpers
{
    /// <summary>
    /// This static class converts SQL Server data type to .NET Framework type
    /// </summary>
    public static class SqlServerDataTypeMapper
    {
        public static string Map(string sqlDataType)
        {
            return sqlDataType switch
            {
                "int" => "Int32",
                "bit" => "Boolean",
                "bigint" => "Int64",
                "tinyint" => "Byte",
                "float" => "Double",
                "time" => "Timespan",
                "smallint" => "Int16",
                "uniqueidentifier" => "Guid",
                "datetimeoffset" => "DateTimeOffset",
                string s when s.Equals("char") || s.Equals("nvarchar") || s.Equals("text") => "String",
                string b when b.Equals("binary") || b.Equals("timestamp") || b.Equals("varbinary") => "Byte[]",
                string n when n.Equals("decimal") || n.Equals("money") || n.Equals("smallmoney") || n.Equals("numeric") => "Decimal",
                string d when d.Equals("date") || d.Equals("datetime") || d.Equals("datetime2") || d.Equals("smalldatetime") => "DateTime",
                _ => "",
            };
        }

        public static Type MapType(string sqlDataType)
        {
            return sqlDataType switch
            {
                "int" => typeof(int),
                "bit" => typeof(bool),
                "bigint" => typeof(long),
                "tinyint" => typeof(byte),
                "float" => typeof(double),
                "time" => typeof(TimeSpan),
                "smallint" => typeof(short),
                "uniqueidentifier" => typeof(Guid),
                "datetimeoffset" => typeof(DateTimeOffset),
                string s when s.Equals("char") || s.Equals("nvarchar") || s.Equals("text") => typeof(string),
                string b when b.Equals("binary") || b.Equals("timestamp") || b.Equals("varbinary") => typeof(Byte[]),
                string n when n.Equals("decimal") || n.Equals("money") || n.Equals("smallmoney") || n.Equals("numeric") => typeof(decimal),
                string d when d.Equals("date") || d.Equals("datetime") || d.Equals("datetime2") || d.Equals("smalldatetime") => typeof(DateTime),
                _ => typeof(string),
            };
        }
    }
}
