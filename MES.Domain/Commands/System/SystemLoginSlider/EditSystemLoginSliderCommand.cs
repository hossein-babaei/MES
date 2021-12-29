namespace MES.Domain.Commands.System.SystemLoginSlider
{
    public class EditSystemLoginSliderCommand : SystemLoginSliderCommand
    {
        public EditSystemLoginSliderCommand()
        {

        }

        public EditSystemLoginSliderCommand(long id, string title, string description, string url, string image, int sequence, long languageId)
        {
            Id = id;
            Title = title;
            Description = description;
            Url = url;
            Image = image;
            Sequence = sequence;
            LanguageId = languageId;
        }
    }
}
