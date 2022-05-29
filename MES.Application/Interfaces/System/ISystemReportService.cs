using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Models.System;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportService : IService<SystemReport, SystemReportViewModel, CreateSystemReportCommand, EditSystemReportCommand, DeleteSystemReportCommand>
    {
        public Task<IPagedList<SystemReportViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportViewModel>> GetAll(PagedListRequestModel requestModel, string query);
    }
}
