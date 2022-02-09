using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace MES.Application.SearchModels
{
    public class ApplicationRoleSearchModel : IdentityRole
    {
        public ICollection<SystemSecurityRolePermissionSearchModel> SystemSecurityRolePermissions_RoleId { get; set; }
    }
}
