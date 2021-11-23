using MES.Application.Library.Configurations;
using System;

namespace MES.Application.Library.StaticContents
{
    public static class PagedListDefaults
    {
        public static int GetPageSize()
        {
            return Convert.ToInt32(ConfigurationManager.AppSetting["Config:DefaultPageSize"]);
        }
    }
}
