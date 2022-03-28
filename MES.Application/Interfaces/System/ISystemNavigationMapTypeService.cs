using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapTypeService : IService<SystemNavigationMapType, SystemNavigationMapTypeViewModel, CreateSystemNavigationMapTypeCommand, EditSystemNavigationMapTypeCommand, DeleteSystemNavigationMapTypeCommand>
    {
        Task<long> GetIdByRowId(string rowId);
        Task<string> GetSystemicNavigationMapTypeRowId();
        Task<IPagedList<SystemNavigationMapTypeViewModel>> GetAll(int pageNumber, int pageSize);
        Task<IPagedList<SystemNavigationMapTypeViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        Task<List<ChangeNavigationMapDropDownViewModel>> GetNavigationMapTypeDropDownData();
    }
}
