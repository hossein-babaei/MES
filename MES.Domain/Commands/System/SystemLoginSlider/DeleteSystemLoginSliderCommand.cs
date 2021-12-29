namespace MES.Domain.Commands.System.SystemLoginSlider
{
    public class DeleteSystemLoginSliderCommand : SystemLoginSliderCommand
    {
        public DeleteSystemLoginSliderCommand()
        {

        }

        public DeleteSystemLoginSliderCommand(long id)
        {
            Id = id;
        }
    }
}
