namespace MES.Domain.Commands.System.SystemNavigationMapIconGallery
{
    public class EditSystemNavigationMapIconGalleryCommand : SystemNavigationMapIconGalleryCommand
    {
        public EditSystemNavigationMapIconGalleryCommand()
        {

        }

        public EditSystemNavigationMapIconGalleryCommand(long id, string iconName)
        {
            Id = id;
            IconName = iconName;
        }
    }
}
