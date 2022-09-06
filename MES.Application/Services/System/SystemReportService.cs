using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extensions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using System.Collections.Generic;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using System.Globalization;
using MES.Application.Library.Models;
using System;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using MES.Application.Library.Enums;
using MES.Application.Library.WhereClauseBuilder.Models;
using MES.Application.Library.WhereClauseBuilder;

namespace MES.Application.Services.System
{
    public class SystemReportService : Service<SystemReport, SystemReportViewModel, CreateSystemReportCommand, EditSystemReportCommand, DeleteSystemReportCommand>, ISystemReportService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISystemReportRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly ISystemTranslateRepository _systemTranslateRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWhereClauseBuilderService _whereClauseBuilderService;

        public SystemReportService(ISystemReportRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService, ISystemLanguageRepository systemLanguageRepository, ISystemTranslateRepository systemTranslateRepository, IHttpContextAccessor httpContextAccessor, IWhereClauseBuilderService whereClauseBuilderService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportCommand(), new EditSystemReportCommand(), new DeleteSystemReportCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
            _systemLanguageRepository = systemLanguageRepository;
            _systemTranslateRepository = systemTranslateRepository;
            _httpContextAccessor = httpContextAccessor;
            _whereClauseBuilderService = whereClauseBuilderService;
        }

        public async Task<List<PresentationNotifierModel>> CopyReport(string id, string title)
        {

            return await _bus.SendCommand(new CopySystemReportCommand { Title = title, RowId = id });
        }

        public async Task<List<PresentationNotifierModel>> CreateSystemReport(CreateSystemReportViewModel input)
        {
            var command = new CreateSystemReportCustomCommand
            {
                ReportDataType = input.ReportDataType,
                ReportType = input.ReportType,
                SystemReportConnectionId = input.SystemReportConnectionId,
                SystemReportQueryDataId = input.SystemReportQueryDataId,
                StoredProcedureName = input.StoredProcedureName,
                Parameters = new List<SystemReportParameterDetailCommand>(),
                MaximumParameterDisplayColumn = input.MaximumParameterDisplayColumn,
                Title = input.Title
            };

            foreach (var item in input.Parameters)
            {
                command.Parameters.Add(new SystemReportParameterDetailCommand
                {
                    LookupPlaceholder = item.LookupPlaceholder,
                    DefaultValue = item.DefaultValue,
                    FilterColumn = item.FilterColumn,
                    FilterColumnType = item.FilterColumnType,
                    FilterOperator = item.FilterOperator,
                    Sequence = item.Sequence,
                    SystemicValueId = item.SystemicValueId,
                    SystemicValueVisibility = item.SystemicValueVisibility,
                    SystemReportParameterId = item.SystemReportParameterId,
                    Row = item.Row,
                    Column = item.Column
                });
            }

            return await _bus.SendCommand(command);
        }

        public async Task<List<PresentationNotifierModel>> EditSystemReport(EditSystemReportViewModel input)
        {
            var command = new EditSystemReportCustomCommand
            {
                Id = input.Id,
                ReportDataType = input.ReportDataType,
                ReportType = input.ReportType,
                SystemReportConnectionId = input.SystemReportConnectionId,
                SystemReportQueryDataId = input.SystemReportQueryDataId,
                StoredProcedureName = input.StoredProcedureName,
                Parameters = new List<SystemReportParameterDetailCommand>(),
                MaximumParameterDisplayColumn = input.MaximumParameterDisplayColumn,
                Title = input.Title
            };

            foreach (var item in input.Parameters)
            {
                command.Parameters.Add(new SystemReportParameterDetailCommand
                {
                    RowId = item.RowId,
                    LookupPlaceholder = item.LookupPlaceholder,
                    DefaultValue = item.DefaultValue,
                    FilterColumn = item.FilterColumn,
                    FilterColumnType = item.FilterColumnType,
                    FilterOperator = item.FilterOperator,
                    Sequence = item.Sequence,
                    SystemicValueId = item.SystemicValueId,
                    SystemicValueVisibility = item.SystemicValueVisibility,
                    SystemReportParameterId = item.SystemReportParameterId,
                    Row = item.Row,
                    Column = item.Column
                });
            }

            return await _bus.SendCommand(command);
        }

        public async Task<IPagedList<SystemReportManagementViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportManagementViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SystemReport>(requestModel, nameof(SystemReport.Title), "asc")).AsNoTracking()
                .ProjectTo<SystemReportManagementViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<EditSystemReportViewModel> GetEditData(string rowId)
        {
            return await _repository.Get().Include(a => a.SystemReportQueryData).Include(a => a.SystemReportConnection).Where(a => a.RowId.Equals(rowId))
                .ProjectTo<EditSystemReportViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<string> GetLastReportCopyRowId()
        {
            return await _repository.Get().Where(a => a.Title.Contains("-Copy")).OrderByDescending(a => a.Id).Select(a => a.RowId).FirstOrDefaultAsync();
        }

        public async Task<string> GetLastReportRowId()
        {
            return await _repository.Get().OrderByDescending(a => a.Id).Select(a => a.RowId).FirstOrDefaultAsync();
        }

        public async Task<SystemReportItemViewerViewModel> GetViewerItem(string rowId)
        {
            var data = await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId))
                .Include(a => a.SystemReportQueryData).Include(a => a.SystemReportConnection)
                .Include(a => a.SystemReportDataParameters_SystemReportId).ThenInclude(a => a.SystemicValue)
                .Include(a => a.SystemReportDataParameters_SystemReportId).ThenInclude(a => a.SystemReportParameter).ThenInclude(a => a.SystemReportListParameter).ThenInclude(a => a.SystemReportListParameterDetails_ReportListParameterId)
                .ProjectTo<SystemReportItemViewerViewModel>(_autoMapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            long currentLanguageId = await _systemLanguageRepository.Get().AsNoTracking().Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).FirstAsync();
            var titleTranslate = await _systemTranslateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(data.Title) && a.LanguageId.Equals(currentLanguageId) && a.Type == SystemTranslateTypes.NavigationMap).Select(a => a.Value).FirstOrDefaultAsync();
            data.Title = titleTranslate == null || string.IsNullOrWhiteSpace(titleTranslate) ? data.Title : titleTranslate;

            var keys = new List<string>();
            foreach (var dataParam in data.SystemReportDataParameters)
            {
                //date conversion
                if (CultureInfo.CurrentCulture.Name == "fa-IR" && !dataParam.SystemicValueId.HasValue && !string.IsNullOrWhiteSpace(dataParam.DefaultValue) && dataParam.SystemReportParameter.ParameterType == SystemReportParameterType.Datepicker)
                {
                    var dateStringArr = dataParam.DefaultValue.Split('/');
                    var date = new DateTime(Convert.ToInt32(dateStringArr[0]), Convert.ToInt32(dateStringArr[1]), Convert.ToInt32(dateStringArr[2]), 0, 0, 0, 0);
                    dataParam.DefaultValue = date.ToString("yyyy/MM/dd");
                }
                //

                keys.Add(dataParam.FilterColumn);
                keys.Add(dataParam.SystemReportParameter.Title);

                if (dataParam.SystemicValueId.HasValue)
                    keys.Add(dataParam.SystemicValue.ValueTitle);

                if (dataParam.SystemReportParameter.SystemReportListParameterId.HasValue)
                {
                    foreach (var listItem in dataParam.SystemReportParameter.SystemReportListParameter.SystemReportListParameters)
                    {
                        keys.Add(listItem.ListKey);
                        keys.Add(listItem.ListValue);
                    }
                }
            }

            keys = keys.Distinct().ToList();

            var translates = await _systemTranslateRepository.Get().AsNoTracking().Where(a => keys.Contains(a.Key) && a.LanguageId.Equals(currentLanguageId) && a.Type == SystemTranslateTypes.ViewsAndContents).Select(a => new { a.Key, a.Value }).ToListAsync();
            foreach (var dataParam in data.SystemReportDataParameters)
            {
                dataParam.FilterColumn = translates.Where(a => a.Key.Equals(dataParam.FilterColumn)).Select(a => a.Value).FirstOrDefault() ?? dataParam.FilterColumn;
                dataParam.SystemReportParameter.Title = translates.Where(a => a.Key.Equals(dataParam.SystemReportParameter.Title)).Select(a => a.Value).FirstOrDefault() ?? dataParam.SystemReportParameter.Title;

                if (dataParam.SystemicValueId.HasValue)
                    dataParam.SystemicValue.ValueTitle = translates.Where(a => a.Key.Equals(dataParam.SystemicValue.ValueTitle)).Select(a => a.Value).FirstOrDefault() ?? dataParam.SystemicValue.ValueTitle;

                if (dataParam.SystemReportParameter.SystemReportListParameterId.HasValue)
                    foreach (var listItem in dataParam.SystemReportParameter.SystemReportListParameter.SystemReportListParameters)
                    {
                        listItem.ListKey = translates.Where(a => a.Key.Equals(listItem.ListKey)).Select(a => a.Value).FirstOrDefault() ?? listItem.ListKey;
                        listItem.ListValue = translates.Where(a => a.Key.Equals(listItem.ListValue)).Select(a => a.Value).FirstOrDefault() ?? listItem.ListValue;
                    }

            }

            //handling lookup titles
            //if (data.SystemReportDataParameters.Any(a => a.SystemReportParameter.ParameterType == SystemReportParameterType.Lookup))
            //{
            //    var lookups = data.SystemReportDataParameters.Where(a => a.SystemReportParameter.ParameterType == SystemReportParameterType.Lookup).ToList();
            //    var searchModels = _memoryCache.Get<List<SystemSearchModelsCacheModel>>(MemoryCacheIds.SystemSearchModel.ToString());

            //    foreach (var lookup in lookups)
            //        lookup.LookupModelName = searchModels.Single(a => a.Id.Equals(Convert.ToInt64(lookup.DefaultValue))).Name;
            //}

            return data;
        }

        public async Task<(string SheetData, byte[] SheetBytes)> ProcessViewerDatasheetPostRequest(ShowReportInputViewModel input)
        {
            var data = await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(input.Id))
                .Include(a => a.SystemReportQueryData).Include(a => a.SystemReportConnection)
                .Include(a => a.SystemReportDataParameters_SystemReportId).ThenInclude(a => a.SystemicValue)
                .Include(a => a.SystemReportDataParameters_SystemReportId).ThenInclude(a => a.SystemReportParameter).ThenInclude(a => a.SystemReportListParameter).ThenInclude(a => a.SystemReportListParameterDetails_ReportListParameterId)
                .ProjectTo<SystemReportItemViewerViewModel>(_autoMapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            foreach (var param in input.Parameters)
            {
                var dataParam = data.SystemReportDataParameters.Single(a => a.Id.Equals(param.Id));
                dataParam.DefaultValue = param.Value;
            }

            var exprData = new List<MakeWhereInputModel>();

            List<(string FilterColumn, ReportFilterOperator FilterOperator, string Value)> filters = new();
            foreach (var item in data.SystemReportDataParameters)
            {
                //processing systemic value
                if (item.SystemicValueId.HasValue)
                {
                    if (item.SystemicValue.ValueType == SystemReportParameterType.Datepicker)
                    {
                        var now = DateTime.Now;

                        if (item.SystemicValue.ValueTitle == "Now")
                            item.DefaultValue = $"{now.Year}/{now.Month}/{now.Day}";

                        else if (item.SystemicValue.ValueTitle == "Beginning of the year")
                            item.DefaultValue = $"{now.Year}/01/01";

                        if (CultureInfo.CurrentCulture.Name.ToLower().Equals("fa-ir"))
                        {
                            var pc = new PersianCalendar();
                            if (item.SystemicValue.ValueTitle == "End of the year")
                            {
                                var firstDay = pc.ToDateTime(pc.GetYear(now), 1, 1, 0, 0, 0, 0);
                                var lastDay = firstDay.AddYears(1).AddTicks(-1);
                                item.DefaultValue = lastDay.ToString("yyyy/MM/dd");
                            }
                            else if (item.SystemicValue.ValueTitle == "Beginning of the month")
                                item.DefaultValue = $"{pc.GetYear(now)}/{pc.GetMonth(now)}/01";

                            else if (item.SystemicValue.ValueTitle == "End of the month")
                            {
                                var firstDay = pc.ToDateTime(pc.GetYear(now), pc.GetMonth(now), 1, 0, 0, 0, 0);
                                var lastDay = firstDay.AddMonths(1).AddTicks(-1);
                                item.DefaultValue = lastDay.ToString("yyyy/MM/dd");
                            }
                            else if (item.SystemicValue.ValueTitle == "Beginning of the week")
                                item.DefaultValue = new DateTime(now.Year, now.Month, now.Day).AddDays(-(int)now.DayOfWeek).AddDays(-1).ToString("yyyy/MM/dd");

                            else if (item.SystemicValue.ValueTitle == "End of the week")
                            {
                                var thisWeekStart = new DateTime(now.Year, now.Month, now.Day).AddDays(-(int)now.DayOfWeek).AddDays(-1);
                                item.DefaultValue = thisWeekStart.AddDays(7).AddTicks(-1).ToString("yyyy/MM/dd");
                            }
                        }
                        else
                        {
                            if (item.SystemicValue.ValueTitle == "End of the year")
                            {
                                var firstDay = new DateTime(now.Year, 1, 1);
                                var lastDay = firstDay.AddYears(1).AddTicks(-1);
                                item.DefaultValue = lastDay.ToString("yyyy/MM/dd");
                            }
                            else if (item.SystemicValue.ValueTitle == "Beginning of the month")
                                item.DefaultValue = $"{now.Year}/{now.Month}/01";

                            else if (item.SystemicValue.ValueTitle == "End of the month")
                            {
                                var firstDay = new DateTime(now.Year, now.Month, 1);
                                var lastDay = firstDay.AddMonths(1).AddTicks(-1);
                                item.DefaultValue = lastDay.ToString("yyyy/MM/dd");
                            }
                            else if (item.SystemicValue.ValueTitle == "Beginning of the week")
                                item.DefaultValue = new DateTime(now.Year, now.Month, now.Day).AddDays(-(int)now.DayOfWeek).ToString("yyyy/MM/dd");

                            else if (item.SystemicValue.ValueTitle == "End of the week")
                            {
                                var thisWeekStart = new DateTime(now.Year, now.Month, now.Day).AddDays(-(int)now.DayOfWeek);
                                item.DefaultValue = thisWeekStart.AddDays(7).AddTicks(-1).ToString("yyyy/MM/dd");
                            }
                        }

                    }
                    else if (item.SystemicValue.ValueType == SystemReportParameterType.Textbox)
                    {
                        if (item.SystemicValue.ValueTitle == "Current User")
                            item.DefaultValue = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    }
                }
                else
                {
                    if (item.FilterColumnType == "DateTime" && Convert.ToInt32(item.DefaultValue.Split('/')[0].PersianToEnglish()) < 1900)
                    {
                        string[] dateString = item.DefaultValue.PersianToEnglish().Split('/');
                        var pc = new PersianCalendar();
                        var date = pc.ToDateTime(Convert.ToInt32(dateString[0]), Convert.ToInt32(dateString[1]), Convert.ToInt32(dateString[2]), 0, 0, 0, 0);
                        item.DefaultValue = $"{date.Year}/{date.Month}/{date.Day}";
                    }
                }

                if (CultureInfo.CurrentCulture.Name == "fa-IR" && (item.FilterColumnType == "DateTime" || (item.SystemicValueId.HasValue && item.SystemicValue.ValueType == SystemReportParameterType.Datepicker)))
                {
                    string[] dateString = item.DefaultValue.Split('/');
                    filters.Add((item.FilterColumn, item.FilterOperator, new DateTime(Convert.ToInt32(dateString[0]), Convert.ToInt32(dateString[1]), Convert.ToInt32(dateString[2]), 0, 0, 0, 0).ToString("yyyy/MM/dd")));
                }
                else
                    filters.Add((item.FilterColumn, item.FilterOperator, item.DefaultValue));

                string op = item.FilterOperator switch
                {
                    ReportFilterOperator.Contains => "%a%",
                    ReportFilterOperator.StartsWith => "a%",
                    ReportFilterOperator.EndsWith => "%a",
                    ReportFilterOperator.Equals => "eq",
                    ReportFilterOperator.GreaterThan => ">",
                    ReportFilterOperator.GreaterThanOrEqual => ">eq",
                    ReportFilterOperator.LessThan => "<",
                    ReportFilterOperator.LessThanOrEqual => "<eq",
                    _ => "eq",
                };
                exprData.Add(new MakeWhereInputModel
                {
                    Glue = "And",
                    TableColumn = item.FilterColumn,
                    Type = op,
                    Status = 1,
                    ColumnRelationType = SystemModelPropertyRelationType.None,
                    Keyword = item.DefaultValue.PersianToEnglish(),
                    ColumnType = item.FilterColumnType
                });
            }

            return await _repository.ProcessViewerDatasheetPostRequest(data.SystemReportConnection.ConnectionString, data.SystemReportQueryData?.QueryString, data.Title, data.ReportDataType, data.StoredProcedureName, filters, exprData);
        }

        public async Task<List<PresentationNotifierModel>> SystemReportNavigationMap(string reportRowId, List<CreateSystemReportNavigationMapViewModel> input)
        {
            var command = new CreateSystemReportNavigationMapCommand
            {
                ReportRowId = reportRowId,
                Items = new List<SystemReportNavigationMapItemsCommand>()
            };

            foreach (var item in input)
            {
                command.Items.Add(new SystemReportNavigationMapItemsCommand
                {
                    Id = item.Id,
                    TypeId = item.TypeId
                });
            }

            return await _bus.SendCommand(command);
        }
    }
}
