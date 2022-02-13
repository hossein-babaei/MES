using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemSearchModelService : IService<SystemSearchModel, SystemSearchModelViewModel, CreateSystemSearchModelCommand, EditSystemSearchModelCommand, DeleteSystemSearchModelCommand>
    {
        public Task<List<SystemSearchModelsCacheModel>> GetModelWithPropertiesForCache();
    }
}
