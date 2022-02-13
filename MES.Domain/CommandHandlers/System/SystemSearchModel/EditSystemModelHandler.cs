using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSearchModel
{
    public class EditSystemSearchModelHandler : IRequestHandler<EditSystemSearchModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSearchModelRepository _repository;

        public EditSystemSearchModelHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSearchModelRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSearchModelCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemSearchModel)_mapper.Map(request, item, typeof(EditSystemSearchModelCommand), typeof(Models.System.SystemSearchModel)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
