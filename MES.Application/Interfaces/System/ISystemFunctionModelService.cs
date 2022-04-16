using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemFunctionModelService : IService<SystemFunctionModel, SystemFunctionModelViewModel, CreateSystemFunctionModelCommand, EditSystemFunctionModelCommand, DeleteSystemFunctionModelCommand>
    {
        public Task<List<SystemFunctionModelWithModelViewModel>> SystemFunctionModelWithModelViews();
    }
}
