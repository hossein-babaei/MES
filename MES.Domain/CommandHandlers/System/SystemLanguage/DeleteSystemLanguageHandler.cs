using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemLanguage
{
    public class DeleteSystemLanguageHandler : IRequestHandler<DeleteSystemLanguageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemLanguageRepository _repository;

        public DeleteSystemLanguageHandler(IMapper mapper, IPresentationNotifier notifier, ISystemLanguageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemLanguageCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.SystemLanguage)_mapper.Map(request, item, typeof(EditSystemLanguageCommand), typeof(Models.SystemLanguage)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
