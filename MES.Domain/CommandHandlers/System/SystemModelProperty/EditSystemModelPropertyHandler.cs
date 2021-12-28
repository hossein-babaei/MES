using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModelProperty
{
    public class EditSystemModelPropertyHandler : IRequestHandler<EditSystemModelPropertyCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModelPropertyRepository _repository;

        public EditSystemModelPropertyHandler(IMapper mapper, IPresentationNotifier notifier, ISystemModelPropertyRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemModelPropertyCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemModelProperty)_mapper.Map(request, item, typeof(EditSystemModelPropertyCommand), typeof(Models.SystemModelProperty)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
