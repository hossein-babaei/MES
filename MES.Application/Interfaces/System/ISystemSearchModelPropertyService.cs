using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSearchModelPropertyService : IService<SystemSearchModelProperty, SystemSearchModelPropertyViewModel, CreateSystemSearchModelPropertyCommand, EditSystemSearchModelPropertyCommand, DeleteSystemSearchModelPropertyCommand>
    {
    }
}
