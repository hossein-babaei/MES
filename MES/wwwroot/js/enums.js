const DateTimePickerType = {
    'time': 0,
    'nullableTime': 1,
    'date': 2,
    'nullableDate': 3,
    'datetime': 4,
    'nullableDatetime': 5
};
Object.freeze(DateTimePickerType);

const InlineEditDataType = {
    'text': 0,
    'bool': 1,
    'enum': 2,
    'date': 3,
    'number': 4
}
Object.freeze(InlineEditDataType);

const SortType = {
    'asc': 0,
    'desc': 1
}
Object.freeze(SortType);

const SystemModelPropertyRelationType = {
    'none': 0,
    'one': 1,
    'many': 2,
    'enum': 3,
    'enumList': 4
}
Object.freeze(SystemModelPropertyRelationType);

const GlobalSearchType = {
    'initial': 0,
    'notInitial': 1,
    'initialLookup': 2,
    'notInitialLookup': 3,
    'initialTree': 4
};
Object.freeze(GlobalSearchType);

const GlobalSearchTemplateType = {
    'full': 0,
    'partial': 1,
    'fullWithGlue': 2
}
Object.freeze(GlobalSearchTemplateType);

const GlobalSearchConditionType = {
    'normal': 0,
    'readOnly': 1
};
Object.freeze(GlobalSearchType);

const NavigationMapTypes =
{
    'url': 0,
    'folder': 1,
    'function': 2
}
Object.freeze(NavigationMapTypes);

const SchedulerPlanTypes =
{
    'oneTime': 0,
    'recurring': 1
}
Object.freeze(SchedulerPlanTypes);

const SchedulerPlanFrequency =
{
    'daily': 0,
    'weekly': 1,
    'monthly': 2
}
Object.freeze(SchedulerPlanFrequency);

const SchedulerPlanDailyFrequence =
{
    'occursOnce': 0,
    'occursEvery': 1
}
Object.freeze(SchedulerPlanDailyFrequence);

const SchedulerActionTypes =
{
    'apiCall': 0,
    'ExecuteQuery': 1
}
Object.freeze(SchedulerActionTypes);

const SearchFormContentType =
{
    'SearchForm': 0,
    'EditForm': 1
}
Object.freeze(SearchFormContentType);

const SystemReportType = {
    'DataSheet': 0
}

const SystemReportDataType =
{
    'Model': 2,
    'Query': 0,
    'StoredProcedures': 1
}
Object.freeze(SystemReportDataType);

const SystemReportParameterType = {
    'List': 0,
    'Numberbox': 1,
    'Datepicker': 2,
    'Lookup': 3,
    'Textbox': 4
}
Object.freeze(SystemReportParameterType);

const ReportFilterOperator =
{
    'Contains': 0,
    'StartsWith': 1,
    'EndsWith': 2,
    'Equals': 3,
    'GreaterThan': 4,
    'GreaterThanOrEqual': 5,
    'LessThan': 6,
    'LessThanOrEqual': 7
}
Object.freeze(ReportFilterOperator);