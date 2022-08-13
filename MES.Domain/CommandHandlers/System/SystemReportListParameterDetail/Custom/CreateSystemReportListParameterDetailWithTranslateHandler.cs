using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportListParameterDetail.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportListParameterDetail.Custom
{
    public class CreateSystemReportListParameterDetailWithTranslateHandler : IRequestHandler<CreateSystemReportListParameterDetailWithTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportListParameterDetailRepository _repository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemLanguageRepository _languageRepository;

        public CreateSystemReportListParameterDetailWithTranslateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportListParameterDetailRepository repository, ISystemTranslateRepository translateRepository, ISystemLanguageRepository languageRepository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _translateRepository = translateRepository;
            _languageRepository = languageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportListParameterDetailWithTranslateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportListParameterDetail>(request));

            var possibleTranslates = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.ListKey) || a.Key.EndsWith($"**{request.ListKey}") || a.Key.Equals(request.ListValue) || a.Key.EndsWith($"**{request.ListValue}")).ToListAsync();
            var languages = await _languageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
            long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

            foreach (var language in languages)
            {
                if (!await _translateRepository.Get().AnyAsync(a => a.Key == request.ListKey && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.ViewsAndContents))
                {
                    var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId) && (a.Key.Equals(request.ListKey) || a.Key.EndsWith($"**{request.ListKey}")));

                    var translateItem = new Models.SystemTranslate
                    {
                        Key = request.ListKey,
                        Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.ListKey : "",
                        LanguageId = language.Id,
                        Type = SystemTranslateTypes.ViewsAndContents,
                        SystemType = SystemTranslateSystemTypes.ViewsAndContents
                    };
                    _translateRepository.Add(translateItem);
                }

                if (!await _translateRepository.Get().AnyAsync(a => a.Key == request.ListValue && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.ViewsAndContents))
                {
                    var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId) && (a.Key.Equals(request.ListValue) || a.Key.EndsWith($"**{request.ListValue}")));

                    var translateItem = new Models.SystemTranslate
                    {
                        Key = request.ListValue,
                        Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.ListValue : "",
                        LanguageId = language.Id,
                        Type = SystemTranslateTypes.ViewsAndContents,
                        SystemType = SystemTranslateSystemTypes.ViewsAndContents
                    };
                    _translateRepository.Add(translateItem);
                }
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
