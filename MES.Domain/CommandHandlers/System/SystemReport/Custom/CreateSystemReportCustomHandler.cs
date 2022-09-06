using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using MES.Application.Library.Extensions;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class CreateSystemReportCustomHandler : IRequestHandler<CreateSystemReportCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;
        private readonly ISystemFunctionRepository _systemFunctionRepository;
        private readonly ISystemRouteRepository _systemRouteRepository;
        private readonly ISystemSubModuleRepository _systemSubModuleRepository;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly ISystemTranslateRepository _systemTranslateRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ISystemReportParameterRepository _systemReportParameterRepository;

        public CreateSystemReportCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository, ISystemFunctionRepository systemFunctionRepository, ISystemRouteRepository systemRouteRepository, ISystemSubModuleRepository systemSubModuleRepository, ISystemTranslateRepository systemTranslateRepository, ISystemLanguageRepository systemLanguageRepository, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, ISystemReportParameterRepository systemReportParameterRepository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _systemFunctionRepository = systemFunctionRepository;
            _systemRouteRepository = systemRouteRepository;
            _systemSubModuleRepository = systemSubModuleRepository;
            _systemTranslateRepository = systemTranslateRepository;
            _systemLanguageRepository = systemLanguageRepository;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _systemReportParameterRepository = systemReportParameterRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportCustomCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.Get().AnyAsync(a => a.Title.Equals(request.Title)))
            {
                _notifier.RaiseError("Error", ErrorMessage.TitleIsDuplicate);
                return await Task.FromResult(_notifier.GetAll());
            }

            var func = new Models.SystemFunction
            {
                Code = "0",
                CreateDate = DateTime.Now,
                Name = request.Title,
                SubModuleId = _systemSubModuleRepository.Get().Where(a => a.Name.Equals("System")).Select(a => a.Id).Single(),
                ValidFrom = DateTime.Now,
                CreatorId = _userManager.GetUserId(_httpContextAccessor.HttpContext.User)
            };

            _systemFunctionRepository.Add(func);

            var item = new Models.System.SystemReport
            {
                SystemFunction = func,
                ReportDataType = request.ReportDataType,
                ReportType = request.ReportType,
                Title = request.Title,
                SystemReportConnectionId = request.SystemReportConnectionId,
                SystemReportQueryDataId = request.SystemReportQueryDataId,
                StoredProcedureName = request.StoredProcedureName,
                MaximumParameterDisplayColumn = request.MaximumParameterDisplayColumn,
                SystemReportDataParameters_SystemReportId = new List<Models.System.SystemReportDataParameter>()
            };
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
                item.SystemReportDataParameters_SystemReportId.Add(new Models.System.SystemReportDataParameter
                {
                    SystemReport = item,
                    SystemReportParameterId = parameter.SystemReportParameterId,
                    DefaultValue = parameter.DefaultValue,
                    LookupPlaceholder = parameter.LookupPlaceholder,
                    FilterColumn = parameter.FilterColumn,
                    FilterOperator = parameter.FilterOperator,
                    FilterColumnType = parameter.FilterColumnType,
                    Sequence = parameter.Sequence,
                    SystemicValueId = parameter.SystemicValueId.HasValue ? parameter.SystemicValueId.Value : null,
                    SystemicValueVisibility = parameter.SystemicValueVisibility,
                    Row = parameter.Row,
                    Column = parameter.Column
                });
            }

            _repository.Add(item);

            var currentTranslate = new Models.SystemTranslate();

            var parameterColumnNames = request.Parameters.Select(a => a.FilterColumn).ToList();
            var languages = await _systemLanguageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
            long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

            var possibleTranslates = await _systemTranslateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(item.Title) || a.Key.EndsWith($"**{item.Title}") || parameterColumnNames.Contains(a.Key)).ToListAsync();

            foreach (var language in languages)
            {
                foreach (var paramColName in parameterColumnNames)
                {
                    var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId) && a.Key.Equals(paramColName));

                    var translateItem = new Models.SystemTranslate
                    {
                        Key = $"{item.Title}**{paramColName}",
                        Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? paramColName : "",
                        LanguageId = language.Id,
                        Type = SystemTranslateTypes.DataAnnotations,
                        SystemType = SystemTranslateSystemTypes.AnnotationDisplayName
                    };
                    _systemTranslateRepository.Add(translateItem);
                }

                if (!await _systemTranslateRepository.Get().AnyAsync(a => a.Key == item.Title && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.NavigationMap))
                {
                    var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId) && (a.Key.Equals(item.Title) || a.Key.EndsWith($"**{item.Title}")));

                    var translateItem = new Models.SystemTranslate
                    {
                        Key = item.Title,
                        Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? item.Title : "",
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
                    currentTranslate = await _systemTranslateRepository.Get().SingleOrDefaultAsync(a => a.Key == item.Title && a.LanguageId == language.Id);
                }
            }

            _systemRouteRepository.Add(new Models.SystemRoute
            {
                ActionName = "Viewer",
                ControllerName = "Report",
                QueryString = item.RowId,
                Type = SystemRouteTypes.Read,
                SystemFunction = func,
                DisplayName = item.Title,
                SystemTranslate = currentTranslate
            });
            
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
