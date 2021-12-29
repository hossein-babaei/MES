namespace MES.Domain.Commands.System.SystemLoginSlider
{
    public class CreateSystemLoginSliderCommand : SystemLoginSliderCommand
    {
        public CreateSystemLoginSliderCommand()
        {

        }

        public CreateSystemLoginSliderCommand(string title, string description, string url, string image, int sequence, long languageId)
        {
            Title = title;
            Description = description;
            Url = url;
            Image = image;
            Sequence = sequence;
            LanguageId = languageId;
        }
    }
}
