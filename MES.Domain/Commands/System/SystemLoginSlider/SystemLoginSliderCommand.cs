using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemLoginSlider
{
    public class SystemLoginSliderCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Image { get; set; }
        public int Sequence { get; set; }
        public long LanguageId { get; set; }
    }
}
