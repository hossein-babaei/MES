using System.Collections.Generic;
using System.Globalization;

namespace Helpers
{
    public class CultureModel
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string NativeName { get; set; }
        public string EnglishName { get; set; }
        public string TwoLetterISOLanguageName { get; set; }
        public string TwoLetterISORegionName { get; set; }
    }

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
