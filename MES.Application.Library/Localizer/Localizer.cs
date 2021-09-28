using MES.Application.Library.Configurations;
using Microsoft.Data.SqlClient;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace MES.Application.Library.Localizer
{
    public class Localizer : ILocalizer
    {
        public async Task<string> Translate(string key)
        {
            using (SqlConnection connection = new(ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"]))
            {
                connection.Open();

                try
                {
                    using SqlCommand command = new($"SELECT SystemTranslate.[Value] FROM SystemTranslate WITH(nolock) " +
                        $"Join SystemLanguage WITH(nolock) ON SystemTranslate.LanguageId=SystemLanguage.Id WHERE SystemLanguage.Name='{CultureInfo.CurrentCulture.Name}' and SystemTranslate.[Key]='{key}'", connection);
                    var x = await command.ExecuteReaderAsync();
                    while (await x.ReadAsync())
                    {
                        key = (string)x[0];
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                await connection.CloseAsync();
            }

            return key;
        }
    }
}
