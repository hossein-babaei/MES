using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemHelp
{
    public class DeleteSystemHelpHandler : IRequestHandler<DeleteSystemHelpCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemHelpRepository _repository;

        public DeleteSystemHelpHandler(IMapper mapper, IPresentationNotifier notifier, ISystemHelpRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemHelpCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.SystemHelp)_mapper.Map(request, item, typeof(EditSystemHelpCommand), typeof(Models.SystemHelp)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
