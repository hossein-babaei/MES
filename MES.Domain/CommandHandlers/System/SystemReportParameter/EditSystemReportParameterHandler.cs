using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportParameter
{
    public class EditSystemReportParameterHandler : IRequestHandler<EditSystemReportParameterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportParameterRepository _repository;

        public EditSystemReportParameterHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportParameterRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportParameterCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportParameter)_autoMapper.Map(request, item, typeof(EditSystemReportParameterCommand), typeof(Models.System.SystemReportParameter)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
