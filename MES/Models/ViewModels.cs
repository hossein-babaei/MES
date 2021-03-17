namespace MES.Models
{
    public class ChangeLanguageDropDownVM
    {
        public string Name { get; set; }
        public string NativeName { get; set; }
        public string RegionName { get; set; }
    }

    public class GroupAnnotationTranslateVM
    {
        public string Key { get; set; }
        public string Model { get; set; }
        public string Value { get; set; }
        public string Language { get; set; }
    }
}
