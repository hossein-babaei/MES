using AutoMapper;
using MediatR;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate
{
    public class EditSystemTranslateHandler : IRequestHandler<EditSystemTranslateCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly ISystemTranslateRepository _repository;

        public EditSystemTranslateHandler(IMapper mapper, ISystemTranslateRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<bool> Handle(EditSystemTranslateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));

            _repository.Update((Models.SystemTranslate)_mapper.Map(request, item, typeof(EditSystemTranslateCommand), typeof(Models.SystemTranslate)));

            return await Task.FromResult(true);
        }
    }
}
