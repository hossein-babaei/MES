using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportParameter.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportParameter.Custom
{
    public class CreateSystemReportParameterWithTranslateHandler : IRequestHandler<CreateSystemReportParameterWithTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportParameterRepository _repository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemLanguageRepository _languageRepository;

        public CreateSystemReportParameterWithTranslateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportParameterRepository repository, ISystemTranslateRepository translateRepository, ISystemLanguageRepository languageRepository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _translateRepository = translateRepository;
            _languageRepository = languageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportParameterWithTranslateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportParameter>(request));

            var possibleTranslates = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.Title) || a.Key.EndsWith($"**{request.Title}")).ToListAsync();
            var languages = await _languageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
            long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

            foreach (var language in languages)
                if (!await _translateRepository.Get().AnyAsync(a => a.Key == request.Title && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.ViewsAndContents))
                {
                    var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId));

                    var translateItem = new Models.SystemTranslate
                    {
                        Key = request.Title,
                        Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.Title : "",
                        LanguageId = language.Id,
                        Type = SystemTranslateTypes.ViewsAndContents,
                        SystemType = SystemTranslateSystemTypes.ViewsAndContents
                    };
                    _translateRepository.Add(translateItem);
                }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
