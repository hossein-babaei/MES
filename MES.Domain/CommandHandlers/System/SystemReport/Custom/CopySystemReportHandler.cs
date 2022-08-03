using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class CopySystemReportHandler : IRequestHandler<CopySystemReportCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;

        public CopySystemReportHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CopySystemReportCommand request, CancellationToken cancellationToken)
        {
            var itemToCopy = await _repository.Get().Include(a => a.SystemReportDataParameters_SystemReportId).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));

            var item = new Models.System.SystemReport()
            {
                ReportDataType = itemToCopy.ReportDataType,
                ReportType = itemToCopy.ReportType,
                SystemReportConnectionId = itemToCopy.SystemReportConnectionId,
                SystemReportQueryDataId = itemToCopy.SystemReportQueryDataId,
                Title = $"{itemToCopy.Title}-Copy",
                SystemReportDataParameters_SystemReportId = new List<Models.System.SystemReportDataParameter>()
            };

            foreach (var dataParam in itemToCopy.SystemReportDataParameters_SystemReportId)
            {
                item.SystemReportDataParameters_SystemReportId.Add(new Models.System.SystemReportDataParameter
                {
                    DefaultValue = dataParam.DefaultValue,
                    FilterColumn = dataParam.FilterColumn,
                    FilterOperator = dataParam.FilterOperator,
                    Sequence = dataParam.Sequence,
                    SystemicValueId = dataParam.SystemicValueId,
                    SystemicValueVisibility = dataParam.SystemicValueVisibility,
                    SystemReport = item,
                    SystemReportParameterId = dataParam.SystemReportParameterId
                });
            }

            _repository.Add(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
