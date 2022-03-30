using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemModelService : IService<SystemModel, SystemModelViewModel, CreateSystemModelCommand, EditSystemModelCommand, DeleteSystemModelCommand>
    {
        public Task<long?> GetIdByRowId(string rowId);
        public Task<IPagedList<SystemModelViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SystemModelViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        public Task<List<SystemModelWithPropetiesForCacheModel>> GetModelWithPropertiesForCache();
    }
}
