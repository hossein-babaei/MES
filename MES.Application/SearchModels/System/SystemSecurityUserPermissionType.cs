using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemSecurityUserPermissionTypeSearchModel
    {
        public long Id { get; set; }

        [EnumDataType(typeof(SystemPermissionTypes))]
        public SystemPermissionTypes Type { get; set; }

        [ForeignKey(nameof(SystemSecurityUserPermission))]
        public long UserPermissionId { get; set; }
        public SystemSecurityUserPermissionSearchModel SystemSecurityUserPermission { get; set; }
    }
}
