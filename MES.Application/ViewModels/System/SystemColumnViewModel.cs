namespace MES.Application.ViewModels.System
{
    public class SystemColumnViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public byte Type { get; set; }
        public bool IsDbRequired { get; set; }
        public int Length { get; set; }
        public long SystemFunctionId { get; set; }
        public string RowId { get; set; }
    }
}
