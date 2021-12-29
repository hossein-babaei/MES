using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemLoginSlider
{
    public class EditSystemLoginSliderHandler : IRequestHandler<EditSystemLoginSliderCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemLoginSliderRepository _repository;

        public EditSystemLoginSliderHandler(IMapper mapper, IPresentationNotifier notifier, ISystemLoginSliderRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemLoginSliderCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemLoginSlider)_mapper.Map(request, item, typeof(EditSystemLoginSliderCommand), typeof(Models.SystemLoginSlider)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
