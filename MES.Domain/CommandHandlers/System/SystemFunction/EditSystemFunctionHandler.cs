using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunction
{
    public class EditSystemFunctionHandler : IRequestHandler<EditSystemFunctionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemFunctionRepository _repository;

        public EditSystemFunctionHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemFunctionRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemFunctionCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemFunction)_autoMapper.Map(request, item, typeof(EditSystemFunctionCommand), typeof(Models.SystemFunction)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
