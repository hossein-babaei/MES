using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemSecurityRolePermissionTypeSearchModel
    {
        public long Id { get; set; }

        [EnumDataType(typeof(SystemPermissionTypes))]
        public SystemPermissionTypes Type { get; set; }

        [ForeignKey(nameof(SystemSecurityRolePermission))]
        public long RolePermissionId { get; set; }
        public SystemSecurityRolePermissionSearchModel SystemSecurityRolePermission { get; set; }
    }
}
