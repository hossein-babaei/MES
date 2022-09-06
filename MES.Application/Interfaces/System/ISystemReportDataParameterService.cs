using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportDataParameterService : IService<SystemReportDataParameter, SystemReportDataParameterViewModel, CreateSystemReportDataParameterCommand, EditSystemReportDataParameterCommand, DeleteSystemReportDataParameterCommand>
    {
        public Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(PagedListRequestModel requestModel, string query);

        public Task<List<SystemReportDataParameterDetailViewModel>> GetReportDataParamterList(long reportId, long queryDataId);
        public Task<List<SystemReportDataParameterDetailViewModel>> GetReportDataParamterList(long reportId, string storedProcedureName);
    }
}
