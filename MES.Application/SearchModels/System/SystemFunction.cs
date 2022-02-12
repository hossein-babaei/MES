using MES.Application.SearchModels.Workflow;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemFunctionSearchModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; } = 0;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string CreatorId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

        [ForeignKey(nameof(SystemSubModule))]
        public long SubModuleId { get; set; }
        public SystemSubModuleSearchModel SystemSubModule { get; set; }

        [ForeignKey(nameof(SystemModel))]
        public long? SystemModelId { get; set; }
        public SystemModelSearchModel SystemModel { get; set; }

        public ICollection<SystemNavigationMapSearchModel> NavigationMaps_FunctionId { get; set; }
        public ICollection<SystemColumnSearchModel> SystemColumns_SystemFunctionId { get; set; }
        public ICollection<SystemRouteSearchModel> SystemSecurityRoutes_FunctionId { get; set; }
        public ICollection<SupportTicketingRoomSearchModel> SupportTicketingRooms_FunctionId { get; set; }
        public ICollection<SupportTicketingSupporterAccessSearchModel> SupportTicketingSupporterAccesses_FunctionId { get; set; }

        public ICollection<SystemSecurityUserPermissionSearchModel> SystemSecurityUserPermissions_FunctionId { get; set; }
        public ICollection<SystemSecurityRolePermissionSearchModel> SystemSecurityRolePermissions_FunctionId { get; set; }

        public ICollection<WorkflowStepSearchModel> WorkflowSteps_FunctionId { get; set; }
    }
}
