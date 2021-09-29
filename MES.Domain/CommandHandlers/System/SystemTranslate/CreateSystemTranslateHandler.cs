using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Interfaces.System;
using Models = MES.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate
{
    public class CreateSystemTranslateHandler : IRequestHandler<CreateSystemTranslateCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly ISystemTranslateRepository _repository;

        public CreateSystemTranslateHandler(IMapper mapper, ISystemTranslateRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public Task<bool> Handle(CreateSystemTranslateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemTranslate>(request));

            return Task.FromResult(true);
        }
    }
}
