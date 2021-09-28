using Microsoft.Extensions.Configuration;

namespace MES.Application.Library.Configurations
{
    /// <summary>
    /// Building appsettings.json as IConfiguration to easily access to the scopes
    /// </summary>
    public class ConfigurationManager
    { 
        public static IConfiguration AppSetting { get; }

        static ConfigurationManager()
        {
            AppSetting = new ConfigurationBuilder()
                    .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();
        }
    }
}
