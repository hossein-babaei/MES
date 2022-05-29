using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportQueryData;
using MES.Domain.Models.System;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportQueryDataService : IService<SystemReportQueryData, SystemReportQueryDataViewModel, CreateSystemReportQueryDataCommand, EditSystemReportQueryDataCommand, DeleteSystemReportQueryDataCommand>
    {
        public Task<IPagedList<SystemReportQueryDataViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportQueryDataViewModel>> GetAll(PagedListRequestModel requestModel, string query);
    }
}
