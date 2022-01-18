using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSubModuleService : IService<SystemSubModule, SystemSubModuleViewModel, CreateSystemSubModuleCommand, EditSystemSubModuleCommand, DeleteSystemSubModuleCommand>
    {
    }
}
