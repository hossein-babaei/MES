using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace MES.Domain.Models
{
    public class ApplicationRole : IdentityRole
    {
        public ICollection<ApplicationUserRole> UserRoles_Role { get; set; }
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions_RoleId { get; set; }
    }
}
