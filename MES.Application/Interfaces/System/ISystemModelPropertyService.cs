using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModelPropertyService : IService<SystemModelProperty, SystemModelPropertyViewModel, CreateSystemModelPropertyCommand, EditSystemModelPropertyCommand, DeleteSystemModelPropertyCommand>
    {
        public Task<IPagedList<SystemModelPropertyViewModel>> GetAll(long modelId, int pageNumber, int pageSize);
        public Task<IPagedList<SystemModelPropertyViewModel>> GetAll(long modelId, PagedListRequestModel requestModel, string query);
        public Task<List<SystemModelPropertyViewModel>> GetModelProperties(long modelId);
    }
}
