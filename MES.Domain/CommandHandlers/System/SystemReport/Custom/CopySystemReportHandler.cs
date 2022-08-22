using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class CopySystemReportHandler : IRequestHandler<CopySystemReportCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;
        private readonly ISystemFunctionRepository _systemFunctionRepository;
        private readonly ISystemRouteRepository _systemRouteRepository;
        private readonly ISystemSubModuleRepository _systemSubModuleRepository;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly ISystemTranslateRepository _systemTranslateRepository;
        private readonly ISystemNavigationMapRepository _navigationMapRepository;
        private readonly IExecuteSqlRawAsyncRepository _executeSqlRawAsync;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CopySystemReportHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository, ISystemFunctionRepository systemFunctionRepository, ISystemRouteRepository systemRouteRepository, ISystemSubModuleRepository systemSubModuleRepository, ISystemLanguageRepository systemLanguageRepository, ISystemTranslateRepository systemTranslateRepository, ISystemNavigationMapRepository navigationMapRepository, IExecuteSqlRawAsyncRepository executeSqlRawAsync, IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _systemFunctionRepository = systemFunctionRepository;
            _systemRouteRepository = systemRouteRepository;
            _systemSubModuleRepository = systemSubModuleRepository;
            _systemLanguageRepository = systemLanguageRepository;
            _systemTranslateRepository = systemTranslateRepository;
            _navigationMapRepository = navigationMapRepository;
            _executeSqlRawAsync = executeSqlRawAsync;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CopySystemReportCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.Get().AnyAsync(a => a.Title.Equals(request.Title)))
            {
                _notifier.RaiseError("Error", ErrorMessage.TitleIsDuplicate);
                return await Task.FromResult(_notifier.GetAll());
            }

            var itemToCopy = await _repository.Get().Include(a => a.SystemReportDataParameters_SystemReportId).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));

            if (string.IsNullOrWhiteSpace(request.Title))
                request.Title = $"{itemToCopy.Title}-Copy";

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

            var item = new Models.System.SystemReport()
            {
                SystemFunction = func,
                ReportDataType = itemToCopy.ReportDataType,
                ReportType = itemToCopy.ReportType,
                SystemReportConnectionId = itemToCopy.SystemReportConnectionId,
                SystemReportQueryDataId = itemToCopy.SystemReportQueryDataId,
                Title = request.Title,
                MaximumParameterDisplayColumn = itemToCopy.MaximumParameterDisplayColumn,
                SystemReportDataParameters_SystemReportId = new List<Models.System.SystemReportDataParameter>()
            };

            foreach (var dataParam in itemToCopy.SystemReportDataParameters_SystemReportId)
            {
                item.SystemReportDataParameters_SystemReportId.Add(new Models.System.SystemReportDataParameter
                {
                    DefaultValue = dataParam.DefaultValue,
                    LookupPlaceholder = dataParam.LookupPlaceholder,
                    FilterColumn = dataParam.FilterColumn,
                    FilterOperator = dataParam.FilterOperator,
                    Sequence = dataParam.Sequence,
                    SystemicValueId = dataParam.SystemicValueId,
                    SystemicValueVisibility = dataParam.SystemicValueVisibility,
                    SystemReport = item,
                    SystemReportParameterId = dataParam.SystemReportParameterId,
                    Row = dataParam.Row,
                    Column = dataParam.Column
                });
            }

            _repository.Add(item);

            var currentTranslate = new Models.SystemTranslate();

            var languages = await _systemLanguageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
            long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

            var thisTitleTranslates = await _systemTranslateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(item.Title) || a.Key.EndsWith($"**{item.Title}")).ToListAsync();

            foreach (var language in languages)
                if (!await _systemTranslateRepository.Get().AnyAsync(a => a.Key == item.Title && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.NavigationMap))
                {
                    var possibleTranslate = thisTitleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId));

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

            var route = new Models.SystemRoute
            {
                ActionName = "Viewer",
                ControllerName = "Report",
                QueryString = item.RowId,
                Type = SystemRouteTypes.Read,
                SystemFunction = func,
                DisplayName = item.Title,
                SystemTranslate = currentTranslate
            };
            _systemRouteRepository.Add(route);

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (global::System.Exception ex)
            {
                throw new global::System.Exception(ex.Message, ex.InnerException);
            }

            //making navigation map
            var itemToCopyRoute = await _systemRouteRepository.Get().AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(itemToCopy.SystemFunctionId)).FirstOrDefaultAsync();
            var currentNavigationMaps = await _navigationMapRepository.Get().Where(a => a.FunctionId.Equals(itemToCopy.SystemFunctionId) && a.RouteId.Equals(itemToCopyRoute.Id)).ToListAsync();
            foreach (var nav in currentNavigationMaps)
            {
                var nMap = new Models.SystemNavigationMap
                {
                    SystemFunction = func,
                    IsChild = true,
                    ParentId = nav.ParentId,
                    SystemSecurityRoute = route,
                    Type = NavigationMapTypes.Function,
                    TypeId = nav.TypeId,
                    Title = request.Title,
                    Sequence = 1,
                    Url = $"/{route.ControllerName}/{route.ActionName}/{route.QueryString}"
                };

                _navigationMapRepository.Add(nMap);

                try
                {
                    await _unitOfWork.CommitAsync();

                    await _executeSqlRawAsync.CreateNavigationMapTreeId(nMap.Id);
                }
                catch (global::System.Exception ex)
                {
                    throw new global::System.Exception(ex.Message, ex.InnerException);
                }
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
