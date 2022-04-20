using MES.Application.Library.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemSecurityRolePermissionSearchModel
    {
        public long Id { get; set; }
     
        [ForeignKey(nameof(ApplicationRole))]
        public string RoleId { get; set; }
        public ApplicationRoleSearchModel ApplicationRole { get; set; }

        [ForeignKey(nameof(SystemModule))]
        public long? ModuleId { get; set; }
        public SystemModuleSearchModel SystemModule { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        public long? SubModuleId { get; set; }
        public SystemSubModuleSearchModel SystemSubModule { get; set; }

        [ForeignKey(nameof(SystemFunction))]
        public long? FunctionId { get; set; }
        public SystemFunctionSearchModel SystemFunction { get; set; }

        [ForeignKey(nameof(Parent))]
        public long? ParentId { get; set; }
        public SystemSecurityRolePermissionSearchModel Parent { get; set; }

        /* public string PermissionType { get; set; }*/ //(byte)SystemPermissionTypes.Deny;

        public ICollection<SystemSecurityRolePermissionTypeSearchModel> Types_RolePermissionId { get; set; }
    }

    public class SystemSecurityRolePermissionTreeSearchModel
    {
        public string Title { get; set; }
    }
}
