using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModelService : IService<SystemModel, SystemModelViewModel, CreateSystemModelCommand, EditSystemModelCommand, DeleteSystemModelCommand>
    {
        public Task<List<SystemModelWithPropetiesForCacheModel>> GetModelWithPropertiesForCache();
    }
}
