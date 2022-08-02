using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class EditSystemReportCustomHandler : IRequestHandler<EditSystemReportCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;

        public EditSystemReportCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.SystemReportDataParameters_SystemReportId).FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            item.ReportDataType = request.ReportDataType;
            item.ReportType = request.ReportType;
            item.SystemReportConnectionId = request.SystemReportConnectionId;
            item.SystemReportQueryDataId = request.SystemReportQueryDataId;
            item.Title = request.Title;
            
            foreach (var parameter in request.Parameters)
            {
                var thisParameter = item.SystemReportDataParameters_SystemReportId.FirstOrDefault(a => a.RowId.Equals(parameter.RowId));
                thisParameter.DefaultValue = parameter.DefaultValue;
                thisParameter.FilterColumn = parameter.FilterColumn;
                thisParameter.FilterOperator = parameter.FilterOperator;
                thisParameter.Sequence = parameter.Sequence;
                thisParameter.SystemicValueId = parameter.SystemicValueId;
                thisParameter.SystemicValueVisibility = parameter.SystemicValueVisibility;
                thisParameter.SystemReportParameterId = parameter.SystemReportParameterId;
            }

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
