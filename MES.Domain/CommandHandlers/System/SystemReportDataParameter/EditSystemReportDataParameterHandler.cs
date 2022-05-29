using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportDataParameter
{
    public class EditSystemReportDataParameterHandler : IRequestHandler<EditSystemReportDataParameterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportDataParameterRepository _repository;

        public EditSystemReportDataParameterHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportDataParameterRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportDataParameterCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportDataParameter)_autoMapper.Map(request, item, typeof(EditSystemReportDataParameterCommand), typeof(Models.System.SystemReportDataParameter)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
