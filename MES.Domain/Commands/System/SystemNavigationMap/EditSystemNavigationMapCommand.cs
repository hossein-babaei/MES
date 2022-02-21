using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;

namespace MES.Domain.Commands.System.SystemNavigationMap
{
    public class EditSystemNavigationMapCommand : SystemNavigationMapCommand
    {
        public EditSystemNavigationMapCommand()
        {

        }

        public EditSystemNavigationMapCommand(long id, string title, NavigationMapTypes type, string url, int sequence, string icon, long parentId, bool isChild, HierarchyId treeId, long typeId, long? functionId, long? routeId)
        {
            Id = id;
            Title = title;
            Type = type;
            Url = url;
            Sequence = sequence;
            Icon = icon;
            ParentId = parentId;
            IsChild = isChild;
            TreeId = treeId;
            TypeId = typeId;
            FunctionId = functionId;
            RouteId = routeId;
        }
    }
}
