namespace MES.Application.ViewModels.System
{
    public class SystemLoginSliderViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; } = "#";
        public string Image { get; set; }
        public int Sequence { get; set; } = 1;
        public long LanguageId { get; set; }
        public string RowId { get; set; }
    }
}
