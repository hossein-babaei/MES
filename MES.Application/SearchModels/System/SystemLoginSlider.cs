using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemLoginSliderSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Image { get; set; }
        public int Sequence { get; set; } = 1;

        [ForeignKey(nameof(SystemLanguage))]
        public long LanguageId { get; set; }
        public SystemLanguageSearchModel SystemLanguage { get; set; }
    }
}
