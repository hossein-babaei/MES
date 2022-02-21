using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSecurityUserPermissionService : IService<SystemSecurityUserPermission, SystemSecurityUserPermissionViewModel, CreateSystemSecurityUserPermissionCommand, EditSystemSecurityUserPermissionCommand, DeleteSystemSecurityUserPermissionCommand>
    {
        public Task<bool> IsUserHasPermission(string userId);
        public Task<List<PresentationNotifierModel>> CreateSecurityUserPermissionDefaultsForUser(string userId);
        public Task<List<SystemSecurityUserPermissionTreeViewModel>> GetTreeByUserId(string userId);
        public Task<List<SystemSecurityUserPermissionForBuildSecurityTreeViewModel>> GetUserPermissionsForBuildSecurityTree(string userId);
    }
}
