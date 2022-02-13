using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemSearchModelPropertyService : Service<SystemSearchModelProperty, SystemSearchModelPropertyViewModel, CreateSystemSearchModelPropertyCommand, EditSystemSearchModelPropertyCommand, DeleteSystemSearchModelPropertyCommand>, ISystemSearchModelPropertyService
    {
        public SystemSearchModelPropertyService(ISystemSearchModelPropertyRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemSearchModelPropertyCommand(), new EditSystemSearchModelPropertyCommand(), new DeleteSystemSearchModelPropertyCommand())
        {
        }
    }
}
