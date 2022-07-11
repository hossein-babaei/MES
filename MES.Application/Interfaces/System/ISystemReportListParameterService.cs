using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportListParameter;
using MES.Domain.Models.System;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportListParameterService : IService<SystemReportListParameter, SystemReportListParameterViewModel, CreateSystemReportListParameterCommand, EditSystemReportListParameterCommand, DeleteSystemReportListParameterCommand>
    {
        public Task<long> GetIdByRowId(string rowId);

        public Task<IPagedList<SystemReportListParameterViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportListParameterViewModel>> GetAll(PagedListRequestModel requestModel);
    }
}
