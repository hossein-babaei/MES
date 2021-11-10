using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompany
{
    public class EditSystemCompanyHandler : IRequestHandler<EditSystemCompanyCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanyRepository _repository;

        public EditSystemCompanyHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanyRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemCompanyCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemCompany)_mapper.Map(request, item, typeof(EditSystemCompanyCommand), typeof(Models.System.SystemCompany)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
