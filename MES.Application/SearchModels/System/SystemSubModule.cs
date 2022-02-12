using MES.Application.Library.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemSubModuleSearchModel
    {
        public long Id { get; set; }

        [SelectedByDefaultForSearch]
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string Note { get; set; }

        [ForeignKey(nameof(SystemModule))]
        public long ModuleId { get; set; }
        public SystemModuleSearchModel SystemModule { get; set; }

        public ICollection<SystemFunctionSearchModel> SystemFunctions_SubModuleId { get; set; }
        public ICollection<SupportTicketingRoomSearchModel> SupportTicketingRooms_SubModuleId { get; set; }
        public ICollection<SupportTicketingSupporterAccessSearchModel> SupportTicketingSupporterAccesses_SubModuleId { get; set; }

        public ICollection<SystemSecurityUserPermissionSearchModel> SystemSecurityUserPermissions_SubModuleId { get; set; }
        public ICollection<SystemSecurityRolePermissionSearchModel> SystemSecurityRolePermissions_SubModuleId { get; set; }
    }
}
