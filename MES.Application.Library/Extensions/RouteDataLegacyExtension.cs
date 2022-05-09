using Microsoft.AspNetCore.Routing;
using System;
using System.Linq;

namespace MES.Application.Library.Extensions
{
    public static class RouteDataLegacyExtension
    {
        public static string GetControllerName(this RouteData routeData)
        {
            var keyArray = routeData.Values.Keys.ToArray();
            var valueArray = routeData.Values.Values.ToArray();

            if (!keyArray.Contains("controller"))
                return string.Empty;

            int controllerIndex = 0;
            for (int i = 0; i < routeData.Values.Keys.Count; i++)
            {
                if (keyArray[i] == "controller")
                    controllerIndex = i;
            }

            return valueArray[controllerIndex].ToString();
        }

        public static string GetActionName(this RouteData routeData)
        {
            var keyArray = routeData.Values.Keys.ToArray();
            var valueArray = routeData.Values.Values.ToArray();

            if (!keyArray.Contains("action"))
                return string.Empty;

            int actionIndex = 0;
            for (int i = 0; i < routeData.Values.Keys.Count; i++)
            {
                if (keyArray[i] == "action")
                    actionIndex = i;
            }

            return valueArray[actionIndex].ToString();
        }
    }
}
