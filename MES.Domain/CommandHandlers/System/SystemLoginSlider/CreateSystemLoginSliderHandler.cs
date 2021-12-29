using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemLoginSlider
{
    public class CreateSystemLoginSliderHandler : IRequestHandler<CreateSystemLoginSliderCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemLoginSliderRepository _repository;

        public CreateSystemLoginSliderHandler(IMapper mapper, IPresentationNotifier notifier, ISystemLoginSliderRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemLoginSliderCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemLoginSlider>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}