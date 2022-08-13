using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemReportParameterService : IService<SystemReportParameter, SystemReportParameterViewModel, CreateSystemReportParameterCommand, EditSystemReportParameterCommand, DeleteSystemReportParameterCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateWithTranslate(SystemReportParameterViewModel input);

        public Task<List<PresentationNotifierModel>> EditWithTranslate(SystemReportParameterViewModel input);

        public Task<SystemReportParameterType> GetParameterTypeById(long reportParameterId);

        public Task<IPagedList<SystemReportParameterViewModel>> GetAll(int pageNumber, int pageSize);

        public Task<IPagedList<SystemReportParameterViewModel>> GetAll(PagedListRequestModel requestModel);
    }
}
