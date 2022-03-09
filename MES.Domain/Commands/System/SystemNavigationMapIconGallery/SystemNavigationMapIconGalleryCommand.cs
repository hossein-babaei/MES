using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemNavigationMapIconGallery
{
    public class SystemNavigationMapIconGalleryCommand : Command
    {
        public long Id { get; set; }
        public string IconName { get; set; }
    }
}
