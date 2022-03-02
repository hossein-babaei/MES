namespace MES.Application.ViewModels.System
{
    public class SystemLanguageViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string NativeName { get; set; }
        public string LanguageShortName { get; set; }
        public string RegionShortName { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
        public string RowId { get; set; }
    }

    public class ChangeLanguageDropDownViewModel
    {
        public string Name { get; set; }
        public string NativeName { get; set; }
        public string RegionShortName { get; set; }
    }
}
