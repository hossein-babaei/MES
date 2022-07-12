using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportListParameterDetail;
using MES.Domain.Models.System;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportListParameterDetailService : IService<SystemReportListParameterDetail, SystemReportListParameterDetailViewModel, CreateSystemReportListParameterDetailCommand, EditSystemReportListParameterDetailCommand, DeleteSystemReportListParameterDetailCommand>
    {
        public Task<IPagedList<SystemReportListParameterDetailViewModel>> GetAll(string id, int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportListParameterDetailViewModel>> GetAll(PagedListRequestModel requestModel);
    }
}
