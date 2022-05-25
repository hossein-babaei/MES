using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportConnection;
using MES.Domain.Models.System;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportConnectionService : IService<SystemReportConnection, SystemReportConnectionViewModel, CreateSystemReportConnectionCommand, EditSystemReportConnectionCommand, DeleteSystemReportConnectionCommand>
    {
        public Task<IPagedList<SystemReportConnectionViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportConnectionViewModel>> GetAll(PagedListRequestModel requestModel, string query);
    }
}
