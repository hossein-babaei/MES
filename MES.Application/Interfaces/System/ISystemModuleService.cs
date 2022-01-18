using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModuleService : IService<SystemModule, SystemModuleViewModel, CreateSystemModuleCommand, EditSystemModuleCommand, DeleteSystemModuleCommand>
    {
    }
}
