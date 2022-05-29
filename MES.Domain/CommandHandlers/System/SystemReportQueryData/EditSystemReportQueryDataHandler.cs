using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportQueryData;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportQueryData
{
    public class EditSystemReportQueryDataHandler : IRequestHandler<EditSystemReportQueryDataCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportQueryDataRepository _repository;

        public EditSystemReportQueryDataHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportQueryDataRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportQueryDataCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportQueryData)_autoMapper.Map(request, item, typeof(EditSystemReportQueryDataCommand), typeof(Models.System.SystemReportQueryData)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
