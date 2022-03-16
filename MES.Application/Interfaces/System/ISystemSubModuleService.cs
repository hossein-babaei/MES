using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSubModuleService : IService<SystemSubModule, SystemSubModuleViewModel, CreateSystemSubModuleCommand, EditSystemSubModuleCommand, DeleteSystemSubModuleCommand>
    {
        public Task<List<SystemSubModuleViewModel>> GetHasFunction();
    }
}
