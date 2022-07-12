using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemSecurityRolePermissionTypeService : Service<SystemSecurityRolePermissionType, SystemSecurityRolePermissionTypeViewModel, CreateSystemSecurityRolePermissionTypeCommand, EditSystemSecurityRolePermissionTypeCommand, DeleteSystemSecurityRolePermissionTypeCommand>, ISystemSecurityRolePermissionTypeService
    {
        private readonly IMediatorHandler _bus;
        private readonly ISystemSecurityRolePermissionTypeRepository _repository;

        public SystemSecurityRolePermissionTypeService(ISystemSecurityRolePermissionTypeRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemSecurityRolePermissionTypeCommand(), new EditSystemSecurityRolePermissionTypeCommand(), new DeleteSystemSecurityRolePermissionTypeCommand())
        {
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> EditRolePermissions(List<SecurityRolePermissionTreeViewModel> changedItems)
        {
            var result = await _bus.SendCommand(new DeleteRolePermissionTypeByPermissionIdListCommand { PermissionIds = changedItems.Select(a => a.Id).ToList() });

            foreach (var item in changedItems)
            {
                result.AddRange(await _bus.SendCommand(new EditRolePermissionsCommand() { Id = item.Id, PermissionTypes = item.PermissionTypes }));
            }
            return result;
        }
    }
}
