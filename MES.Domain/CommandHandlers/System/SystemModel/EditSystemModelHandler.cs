using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModel
{
    public class EditSystemModelHandler : IRequestHandler<EditSystemModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModelRepository _repository;

        public EditSystemModelHandler(IMapper mapper, IPresentationNotifier notifier, ISystemModelRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemModelCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemModel)_mapper.Map(request, item, typeof(EditSystemModelCommand), typeof(Models.SystemModel)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
