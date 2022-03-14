using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModelPropertyService : IService<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>
    {
        public Task<List<SystemModelPropertyViewModel>> GetModelProperties(long modelId);
    }
}
