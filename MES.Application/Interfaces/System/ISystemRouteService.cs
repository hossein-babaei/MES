using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemRouteService : IService<SystemRoute, SystemRouteViewModel, CreateSystemRouteCommand, EditSystemRouteCommand, DeleteSystemRouteCommand>
    {
        public Task<IPagedList<SystemRouteManagementViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SystemRouteManagementViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        public Task<List<SystemRouteWithFunctionViewModel>> GetSystemRouteWithFunctionName();
        public Task<List<SystemRouteViewModel>> GetRoutesWithoutFunction();
        public Task<List<SystemRouteViewModel>> GetRoutesWithoutFunction(long[] selectedRoutes);
        public Task<SystemRouteFunctionRoutePairViewModel> FindFunctionIdAndRouteIdByRouteName(string displayName);
        public Task<List<SystemRouteWithFunctionModel>> SystemRouteWithFunction(string languageName);
        public Task<FunctionRouteByTypeViewModel> FunctionRouteByType(long functionId, SystemRouteTypes type);
    }
}
