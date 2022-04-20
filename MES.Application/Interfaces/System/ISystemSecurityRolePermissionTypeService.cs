using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSecurityRolePermissionTypeService : IService<SystemSecurityRolePermissionType, SystemSecurityRolePermissionTypeViewModel, CreateSystemSecurityRolePermissionTypeCommand, EditSystemSecurityRolePermissionTypeCommand, DeleteSystemSecurityRolePermissionTypeCommand>
    {
        public Task<List<PresentationNotifierModel>> EditRolePermissions(List<SecurityRolePermissionTreeViewModel> changedItems);
    }
}
