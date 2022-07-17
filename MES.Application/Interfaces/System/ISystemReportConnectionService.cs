using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportConnection;
using MES.Domain.Models.System;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportConnectionService : IService<SystemReportConnection, SystemReportConnectionViewModel, CreateSystemReportConnectionCommand, EditSystemReportConnectionCommand, DeleteSystemReportConnectionCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateWithConnectionStringValidation(SystemReportConnectionViewModel input);
        public Task<List<PresentationNotifierModel>> EditWithConnectionStringValidation(SystemReportConnectionViewModel input);

        public Task<IPagedList<SystemReportConnectionViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportConnectionViewModel>> GetAll(PagedListRequestModel requestModel);

        public Task<List<(string ColumnName, string ColumnType)>> GetQueryProperties(long reportQueryDataId, long reportConnectionId);
        public Task<SystemReportConnectionViewModel> GetReportWizardSingleConnection();
    }
}
