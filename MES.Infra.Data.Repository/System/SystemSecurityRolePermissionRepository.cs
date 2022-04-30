using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityRolePermissionRepository : Repository<SystemSecurityRolePermission>, ISystemSecurityRolePermissionRepository
    {
        public SystemSecurityRolePermissionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemSecurityRolePermission systemSecurityRolePermission)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
