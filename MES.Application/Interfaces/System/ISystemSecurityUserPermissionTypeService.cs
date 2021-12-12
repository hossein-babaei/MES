using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSecurityUserPermissionTypeService : IService<SystemSecurityUserPermissionType, SystemSecurityUserPermissionTypeViewModel, CreateSystemSecurityUserPermissionTypeCommand, EditSystemSecurityUserPermissionTypeCommand, DeleteSystemSecurityUserPermissionTypeCommand>
    {
        public Task<List<PresentationNotifierModel>> EditUserPermissions(List<SystemSecurityUserPermissionTreeViewModel> changedItems);
    }
}
