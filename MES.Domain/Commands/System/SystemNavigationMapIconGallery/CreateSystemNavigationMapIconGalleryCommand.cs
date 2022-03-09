namespace MES.Domain.Commands.System.SystemNavigationMapIconGallery
{
    public class CreateSystemNavigationMapIconGalleryCommand : SystemNavigationMapIconGalleryCommand
    {
        public CreateSystemNavigationMapIconGalleryCommand()
        {

        }

        public CreateSystemNavigationMapIconGalleryCommand(string iconName)
        {
            IconName = iconName;
        }
    }
}
