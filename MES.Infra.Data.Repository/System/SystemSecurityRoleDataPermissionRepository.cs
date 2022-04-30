using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.System
{
    public class SystemSecurityRoleDataPermissionRepository : Repository<SystemSecurityRoleDataPermission>, ISystemSecurityRoleDataPermissionRepository
    {
        public SystemSecurityRoleDataPermissionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemSecurityRoleDataPermission systemSecurityRoleDataPermission)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
