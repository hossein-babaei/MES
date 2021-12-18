using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModelPropertyService : IService<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>
    {
    }
}
