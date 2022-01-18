using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemFunctionService : Service<SystemFunction, SystemFunctionViewModel, CreateSystemFunctionCommand, EditSystemFunctionCommand, DeleteSystemFunctionCommand>, ISystemFunctionService
    {
        public SystemFunctionService(ISystemFunctionRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemFunctionCommand(), new EditSystemFunctionCommand(), new DeleteSystemFunctionCommand())
        {
        }
    }
}
