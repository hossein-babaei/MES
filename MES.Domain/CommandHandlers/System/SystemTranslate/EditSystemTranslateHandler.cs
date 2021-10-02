using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate
{
    public class EditSystemTranslateHandler : IRequestHandler<EditSystemTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemTranslateRepository _repository;

        public EditSystemTranslateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemTranslateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemTranslateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemTranslate)_mapper.Map(request, item, typeof(EditSystemTranslateCommand), typeof(Models.SystemTranslate)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
