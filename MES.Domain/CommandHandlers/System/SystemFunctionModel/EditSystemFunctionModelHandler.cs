using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunctionModel
{
    public class EditSystemFunctionModelHandler : IRequestHandler<EditSystemFunctionModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemFunctionModelRepository _repository;

        public EditSystemFunctionModelHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemFunctionModelRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemFunctionModelCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemFunctionModel)_autoMapper.Map(request, item, typeof(EditSystemFunctionModelCommand), typeof(Models.System.SystemFunctionModel)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
