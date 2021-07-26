using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace MES.Domain.Models
{
    public class ApplicationRole : IdentityRole
    {
        public ICollection<SystemSecurityRolePermission> SystemSecurityRolePermissions { get; set; }
    }
}
