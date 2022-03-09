namespace MES.Domain.Commands.System.SystemNavigationMapIconGallery
{
    public class DeleteSystemNavigationMapIconGalleryCommand : SystemNavigationMapIconGalleryCommand
    {
        public DeleteSystemNavigationMapIconGalleryCommand()
        {

        }

        public DeleteSystemNavigationMapIconGalleryCommand(long id)
        {
            Id = id;
        }
    }
}
