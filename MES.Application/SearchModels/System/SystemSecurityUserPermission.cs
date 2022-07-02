using MES.Application.Library.Attributes;
using MES.Application.ViewModels.System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemSecurityUserPermissionSearchModel
    {
        public long Id { get; set; }
        public string TreeId { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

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
        public SystemSecurityUserPermissionSearchModel Parent { get; set; }


        /*public string PermissionType { get; set; }*/ //(byte)SystemPermissionTypes.NotSet;

        public string RolePermissionType { get; set; }

        public ICollection<SystemSecurityUserPermissionTypeSearchModel> Types_UserPermissionId { get; set; }
    }

    [RelatedModel(nameof(SystemSecurityUserPermissionTreeViewModel))]
    [SearchModelPath("/Account/UserPermission_Search", "")]
    public class SystemSecurityUserPermissionTreeSearchModel
    {
        [SelectedByDefaultForSearch]
        [LookupDisplayValue]
        [LookupStatus]
        public string Title { get; set; }
    }
}
