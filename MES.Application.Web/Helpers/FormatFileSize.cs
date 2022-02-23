using System;

namespace MES.Application.Web.Helpers
{
    public static class FormatFileSize
    {
        public static string Format(string inputSize)
        {
            decimal fileSize = Convert.ToDecimal(inputSize);
            string size;
            if (fileSize >= 1000000000)
                size = Math.Round(fileSize / 1000000000, 2) + " GB";
            else if (fileSize < 1000000000 && fileSize >= 1000000)
                size = Math.Round(fileSize / 1000000, 2) + " MB";
            else if (fileSize < 1000000 && fileSize >= 1000)
                size = Math.Round(fileSize / 1000, 2) + " KB";
            else
                size = fileSize.ToString("00") + "B";

            return size;
        }
    }
}
