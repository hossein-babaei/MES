using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemModuleService : Service<SystemModule, SystemModuleViewModel, CreateSystemModuleCommand, EditSystemModuleCommand, DeleteSystemModuleCommand>, ISystemModuleService
    {
        public SystemModuleService(ISystemModuleRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemModuleCommand(), new EditSystemModuleCommand(), new DeleteSystemModuleCommand())
        {
        }
    }
}
