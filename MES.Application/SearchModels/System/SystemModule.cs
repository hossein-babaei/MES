using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class SystemModuleSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
            
        public ICollection<SystemSubModuleSearchModel> SubModules { get; set; }

        public ICollection<SystemSecurityUserPermissionSearchModel> SystemSecurityUserPermissions_ModuleId { get; set; }
        public ICollection<SystemSecurityRolePermissionSearchModel> SystemSecurityRolePermissions_ModuleId { get; set; }
    }
}
