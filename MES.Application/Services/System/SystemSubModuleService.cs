using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemSubModuleService : Service<SystemSubModule, SystemSubModuleViewModel, CreateSystemSubModuleCommand, EditSystemSubModuleCommand, DeleteSystemSubModuleCommand>, ISystemSubModuleService
    {
        public SystemSubModuleService(ISystemSubModuleRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemSubModuleCommand(), new EditSystemSubModuleCommand(), new DeleteSystemSubModuleCommand())
        {
        }
    }
}
