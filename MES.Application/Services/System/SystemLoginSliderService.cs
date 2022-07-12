using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemLoginSliderService : Service<SystemLoginSlider, SystemLoginSliderViewModel, CreateSystemLoginSliderCommand, EditSystemLoginSliderCommand, DeleteSystemLoginSliderCommand>, ISystemLoginSliderService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemLoginSliderRepository _repository;

        public SystemLoginSliderService(ISystemLoginSliderRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemLoginSliderCommand(), new EditSystemLoginSliderCommand(), new DeleteSystemLoginSliderCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<bool> Any(long languageId)
        {
            return await _repository.Get().AnyAsync(a => a.LanguageId.Equals(languageId));
        }

        public async Task<bool> Any(long id, int sequence, long languageId)
        {
            return await _repository.Get().AnyAsync(a => a.Sequence.Equals(sequence) && !a.Id.Equals(id) && a.LanguageId.Equals(languageId));
        }

        public async Task<List<SystemLoginSliderViewModel>> GetByLanguageId(long languageId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.LanguageId.Equals(languageId)).ProjectTo<SystemLoginSliderViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Sequence).ToListAsync();
        }

        public async Task<int> MaxSequence(long languageId)
        {
            return await _repository.Get().Where(a => a.LanguageId.Equals(languageId)).MaxAsync(a => a.Sequence);
        }
    }
}
