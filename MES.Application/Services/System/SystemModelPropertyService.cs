using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemModelPropertyService : Service<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>, ISystemModelPropertyService
    {
        public SystemModelPropertyService(ISystemModelPropertyRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemModelPropertyCommand(), new EditSystemModelPropertyCommand(), new DeleteSystemModelPropertyCommand())
        {
        }
    }
}
