namespace MES.Application.ViewModels.System
{
    public class SystemEnumValueViewModel
    {
        public long Id { get; set; }
        public string EnumValName { get; set; }
        public int EnumValValue { get; set; }
        public long EnumId { get; set; }
        public string RowId { get; set; }
    }

    public class EnumNameValuePairViewModel
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
