using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemSecurityUserPermissionTypeService : Service<SystemSecurityUserPermissionType, SystemSecurityUserPermissionTypeViewModel, CreateSystemSecurityUserPermissionTypeCommand, EditSystemSecurityUserPermissionTypeCommand, DeleteSystemSecurityUserPermissionTypeCommand>, ISystemSecurityUserPermissionTypeService
    {
        private readonly IMediatorHandler _bus;
        private readonly ISystemSecurityUserPermissionTypeRepository _repository;

        public SystemSecurityUserPermissionTypeService(ISystemSecurityUserPermissionTypeRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemSecurityUserPermissionTypeCommand(), new EditSystemSecurityUserPermissionTypeCommand(), new DeleteSystemSecurityUserPermissionTypeCommand())
        {
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> EditUserPermissions(List<SystemSecurityUserPermissionTreeViewModel> changedItems)
        {
            var result = await _bus.SendCommand(new DeleteUserPermissionTypeByPermissionIdListCommand { PermissionIds = changedItems.Select(a => a.Id).ToList() });

            foreach (var item in changedItems)
            {
                result.AddRange(await _bus.SendCommand(new EditUserPermissionsCommand() { Id = item.Id, PermissionTypes = item.PermissionTypes }));
            }
            return result;
        }
    }
}
