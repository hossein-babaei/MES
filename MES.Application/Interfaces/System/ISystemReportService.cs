using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportService : IService<SystemReport, SystemReportViewModel, CreateSystemReportCommand, EditSystemReportCommand, DeleteSystemReportCommand>
    {
        public Task<List<PresentationNotifierModel>> CopyReport(string id, string title);

        public Task<List<PresentationNotifierModel>> CreateSystemReport(CreateSystemReportViewModel input);

        public Task<List<PresentationNotifierModel>> EditSystemReport(EditSystemReportViewModel input);

        public Task<IPagedList<SystemReportManagementViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportManagementViewModel>> GetAll(PagedListRequestModel requestModel);

        public Task<EditSystemReportViewModel> GetEditData(string rowId);

        public Task<string> GetLastReportCopyRowId();

        public Task<string> GetLastReportRowId();

        public Task<SystemReportItemViewerViewModel> GetViewerItem(string rowId);

        public Task<(string SheetData, byte[] SheetBytes)> ProcessViewerDatasheetPostRequest(ShowReportInputViewModel input);

        public Task<List<PresentationNotifierModel>> SystemReportNavigationMap(string reportRowId, List<CreateSystemReportNavigationMapViewModel> input);
    }
}
