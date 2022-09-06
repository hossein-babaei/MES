using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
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
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISystemReportParameterRepository _systemReportParameterRepository;

        public EditSystemReportCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository, ISystemFunctionRepository systemFunctionRepository, ISystemRouteRepository systemRouteRepository, ISystemLanguageRepository systemLanguageRepository, ISystemTranslateRepository systemTranslateRepository, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, ISystemReportParameterRepository systemReportParameterRepository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _systemFunctionRepository = systemFunctionRepository;
            _systemRouteRepository = systemRouteRepository;
            _systemLanguageRepository = systemLanguageRepository;
            _systemTranslateRepository = systemTranslateRepository;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _systemReportParameterRepository = systemReportParameterRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.SystemReportDataParameters_SystemReportId).FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            string oldTitle = item.Title;

            var languages = await _systemLanguageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
            long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

            //if user entered new title, we change function name and route display name and delete existing translates and creating new translates
            if (item.Title != request.Title)
            {
                //updating function
                var function = await _systemFunctionRepository.Get().SingleOrDefaultAsync(a => a.Id.Equals(item.SystemFunctionId));
                function.Name = request.Title;
                function.CreatorId = _userManager.GetUserId(_httpContextAccessor.HttpContext.User);
                //

                //removing translates
                var currentTranslates = await _systemTranslateRepository.Get().Where(a => a.Key.Equals(request.Title) && a.Type == SystemTranslateTypes.NavigationMap).ToListAsync();
                _systemTranslateRepository.DeleteRange(currentTranslates);
                //

                //creating new translates
                var currentTranslate = new Models.SystemTranslate();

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
            item.StoredProcedureName = request.StoredProcedureName;
            item.Title = request.Title;
            item.MaximumParameterDisplayColumn = request.MaximumParameterDisplayColumn;

            var removedParameters = item.SystemReportDataParameters_SystemReportId.Where(a => !request.Parameters.Select(b => b.RowId).Contains(a.RowId)).ToList();
            if (removedParameters.Any())
                foreach (var itemToRemoved in removedParameters)
                    item.SystemReportDataParameters_SystemReportId.Remove(itemToRemoved);


            foreach (var parameter in request.Parameters)
            {
                parameter.DefaultValue = parameter.DefaultValue.PersianToEnglish();
                //handling date conversion
                if (CultureInfo.CurrentCulture.Name == "fa-IR" && !parameter.SystemicValueId.HasValue && !string.IsNullOrWhiteSpace(parameter.DefaultValue))
                {
                    var parameterType = await _systemReportParameterRepository.Get().AsNoTracking().Where(a => a.Id.Equals(parameter.SystemReportParameterId)).Select(a => a.ParameterType).FirstAsync();
                    if (parameterType == SystemReportParameterType.Datepicker)
                    {
                        var dateStringArr = parameter.DefaultValue.Split('/');
                        var pc = new PersianCalendar();
                        var date = pc.ToDateTime(Convert.ToInt32(dateStringArr[0]), Convert.ToInt32(dateStringArr[1]), Convert.ToInt32(dateStringArr[2]), 0, 0, 0, 0);
                        parameter.DefaultValue = $"{date.Year}/{date.Month}/{date.Day}";
                    }
                }
                //
                var thisParameter = item.SystemReportDataParameters_SystemReportId.FirstOrDefault(a => a.RowId.Equals(parameter.RowId));
                if (thisParameter is null)
                {
                    item.SystemReportDataParameters_SystemReportId.Add(new Models.System.SystemReportDataParameter
                    {
                        DefaultValue = parameter.DefaultValue,
                        LookupPlaceholder = parameter.LookupPlaceholder,
                        FilterColumn = parameter.FilterColumn,
                        FilterColumnType = parameter.FilterColumnType,
                        FilterOperator = parameter.FilterOperator,
                        Sequence = parameter.Sequence,
                        SystemicValueId = parameter.SystemicValueId.HasValue ? parameter.SystemicValueId.Value : null,
                        SystemicValueVisibility = parameter.SystemicValueVisibility,
                        SystemReport = item,
                        SystemReportParameterId = parameter.SystemReportParameterId,
                        Row = parameter.Row,
                        Column = parameter.Column
                    });
                }
                else
                {
                    thisParameter.DefaultValue = parameter.DefaultValue;
                    thisParameter.LookupPlaceholder = parameter.LookupPlaceholder;
                    thisParameter.FilterColumn = parameter.FilterColumn;
                    thisParameter.FilterColumnType = parameter.FilterColumnType;
                    thisParameter.FilterOperator = parameter.FilterOperator;
                    thisParameter.Sequence = parameter.Sequence;
                    thisParameter.SystemicValueId = parameter.SystemicValueId;
                    thisParameter.SystemicValueVisibility = parameter.SystemicValueVisibility;
                    thisParameter.SystemReportParameterId = parameter.SystemReportParameterId;
                    thisParameter.Row = parameter.Row;
                    thisParameter.Column = parameter.Column;
                }

                List<Models.SystemTranslate> oldColumnTranslates = await _systemTranslateRepository.Get().Where(a => a.Key.StartsWith($"{oldTitle}**") && a.Type == SystemTranslateTypes.DataAnnotations).ToListAsync();
                if (oldColumnTranslates.Any(a => a.Key.Equals($"{oldTitle}**{parameter.FilterColumn}")))
                {
                    var translates = oldColumnTranslates.Where(a => a.Key.Equals($"{oldTitle}**{parameter.FilterColumn}")).ToList();
                    foreach (var translateItem in translates)
                    {
                        _systemTranslateRepository.Add(new Models.SystemTranslate
                        {
                            Key = $"{item.Title}**{parameter.FilterColumn}",
                            Value = translateItem.Value,
                            LanguageId = translateItem.LanguageId,
                            Type = SystemTranslateTypes.DataAnnotations,
                            SystemType = SystemTranslateSystemTypes.AnnotationDisplayName
                        });
                    }
                }
                else
                {
                    foreach (var language in languages)
                    {
                        _systemTranslateRepository.Add(new Models.SystemTranslate
                        {
                            Key = $"{item.Title}**{parameter.FilterColumn}",
                            Value = CultureInfo.CurrentCulture.Name == language.Name ? parameter.FilterColumn : "",
                            LanguageId = language.Id,
                            Type = SystemTranslateTypes.DataAnnotations,
                            SystemType = SystemTranslateSystemTypes.AnnotationDisplayName
                        });
                    }
                }

                _systemTranslateRepository.DeleteRange(oldColumnTranslates);
            }

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
