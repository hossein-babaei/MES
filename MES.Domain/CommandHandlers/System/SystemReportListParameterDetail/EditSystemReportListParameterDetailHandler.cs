using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportListParameterDetail;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportListParameterDetail
{
    public class EditSystemReportListParameterDetailHandler : IRequestHandler<EditSystemReportListParameterDetailCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportListParameterDetailRepository _repository;

        public EditSystemReportListParameterDetailHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportListParameterDetailRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportListParameterDetailCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportListParameterDetail)_autoMapper.Map(request, item, typeof(EditSystemReportListParameterDetailCommand), typeof(Models.System.SystemReportListParameterDetail)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
