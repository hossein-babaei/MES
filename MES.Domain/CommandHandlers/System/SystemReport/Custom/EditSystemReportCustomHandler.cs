using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class EditSystemReportCustomHandler : IRequestHandler<EditSystemReportCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;
        private readonly ISystemFunctionRepository _systemFunctionRepository;
        private readonly ISystemRouteRepository _systemRouteRepository;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly ISystemTranslateRepository _systemTranslateRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditSystemReportCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository, ISystemFunctionRepository systemFunctionRepository, ISystemRouteRepository systemRouteRepository, ISystemLanguageRepository systemLanguageRepository, ISystemTranslateRepository systemTranslateRepository, UserManager<ApplicationUser> userManager)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _systemFunctionRepository = systemFunctionRepository;
            _systemRouteRepository = systemRouteRepository;
            _systemLanguageRepository = systemLanguageRepository;
            _systemTranslateRepository = systemTranslateRepository;
            _userManager = userManager;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.SystemReportDataParameters_SystemReportId).FirstOrDefaultAsync(a => a.Id.Equals(request.Id));

            //if user entered new title, we change function name and route display name and delete existing translates and creating new translates
            if (item.Title != request.Title)
            {
                //updating function
                var function = await _systemFunctionRepository.Get().SingleOrDefaultAsync(a => a.Id.Equals(item.SystemFunctionId));
                function.Name = request.Title;
                function.CreatorId = _userManager.GetUserId(ClaimsPrincipal.Current);
                //

                //removing translates
                var currentTranslates = await _systemTranslateRepository.Get().Where(a => a.Key.Equals(request.Title) && a.Type == SystemTranslateTypes.NavigationMap).ToListAsync();
                _systemTranslateRepository.DeleteRange(currentTranslates);
                //

                //creating new translates
                var currentTranslate = new Models.SystemTranslate();
                var languages = await _systemLanguageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
                long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

                var thisTitleTranslates = await _systemTranslateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.Title) || a.Key.EndsWith($"**{request.Title}")).ToListAsync();

                foreach (var language in languages)
                    if (!await _systemTranslateRepository.Get().AnyAsync(a => a.Key == request.Title && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.NavigationMap))
                    {
                        var possibleTranslate = thisTitleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId));

                        var translateItem = new Models.SystemTranslate
                        {
                            Key = request.Title,
                            Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.Title : "",
                            LanguageId = language.Id,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap
                        };
                        _systemTranslateRepository.Add(translateItem);

                        if (currentLanguageId == language.Id)
                            currentTranslate = translateItem;
                    }
                    else
                    {
                        currentTranslate = await _systemTranslateRepository.Get().SingleOrDefaultAsync(a => a.Key == request.Title && a.LanguageId == language.Id);
                    }
                //

                //updating route
                var relatedRoute = await _systemRouteRepository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.QueryString.Equals(item.RowId) && a.FunctionId.Equals(function.Id));
                relatedRoute.DisplayName = request.Title;
                //
            }


            item.ReportDataType = request.ReportDataType;
            item.ReportType = request.ReportType;
            item.SystemReportConnectionId = request.SystemReportConnectionId;
            item.SystemReportQueryDataId = request.SystemReportQueryDataId;
            item.Title = request.Title;
            
            foreach (var parameter in request.Parameters)
            {
                var thisParameter = item.SystemReportDataParameters_SystemReportId.FirstOrDefault(a => a.RowId.Equals(parameter.RowId));
                thisParameter.DefaultValue = parameter.DefaultValue;
                thisParameter.FilterColumn = parameter.FilterColumn;
                thisParameter.FilterOperator = parameter.FilterOperator;
                thisParameter.Sequence = parameter.Sequence;
                thisParameter.SystemicValueId = parameter.SystemicValueId;
                thisParameter.SystemicValueVisibility = parameter.SystemicValueVisibility;
                thisParameter.SystemReportParameterId = parameter.SystemReportParameterId;
            }

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
