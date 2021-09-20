using MES.Mvc.Configurations;
using System;

namespace MES.Mvc.Helpers.Controller
{
    public static class PagedListDefaults
    {
        public static int GetPageSize()
        {
            return Convert.ToInt32(ConfigurationManager.AppSetting["Config:DefaultPageSize"]);
        }
    }
}
