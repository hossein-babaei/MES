using System;

namespace MES.Application.Library.Extensions
{
    public static class UnixTimestamp
    {
        /// <summary>
        /// Converts a Unix timestamp into a System.DateTime
        /// </summary>
        /// <param name="timestamp">The Unix timestamp in milliseconds to convert, as a double</param>
        /// <returns>DateTime obtained through conversion</returns>
        public static DateTime ConvertFromUnixTimestamp(double timestamp)
        {
            DateTime origin = new(1970, 1, 1, 0, 0, 0, 0);
            return origin.AddMilliseconds(timestamp);
        }

        public static DateTime ConvertFromUnixTimestamp(string timestamp)
        {
            DateTime origin = new(1970, 1, 1, 0, 0, 0, 0);
            return origin.AddMilliseconds(Convert.ToDouble(timestamp));
        }
    }
}
