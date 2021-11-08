using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemMail
{
    public class EditSystemMailHandler : IRequestHandler<EditSystemMailCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemMailRepository _repository;

        public EditSystemMailHandler(IMapper mapper, IPresentationNotifier notifier, ISystemMailRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemMailCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemMail)_mapper.Map(request, item, typeof(EditSystemMailCommand), typeof(Models.System.SystemMail)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
