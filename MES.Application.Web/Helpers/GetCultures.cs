using MES.Application.Web.Helpers.Models;
using System.Collections.Generic;
using System.Globalization;

namespace MES.Application.Web.Helpers
{
    public class GetCultures
    {
        public List<CultureModel> GetAll()
        {
            var list = new List<CultureModel>();

            foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures & ~CultureTypes.NeutralCultures))
            {
                list.Add(new CultureModel
                {
                    DisplayName = culture.DisplayName,
                    EnglishName = culture.EnglishName,
                    NativeName = culture.NativeName,
                    Name = culture.Name,
                    TwoLetterISOLanguageName = culture.TwoLetterISOLanguageName,
                    TwoLetterISORegionName = new RegionInfo(culture.Name).TwoLetterISORegionName
                });
            }

            return list;
        }
    }
}
