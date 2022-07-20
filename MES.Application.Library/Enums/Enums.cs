using System.Linq.Expressions;

namespace MES.Application.Library.Enums
{
    /// <summary>
    /// Type of notifications that send to views
    /// </summary>
    /// 
    public enum CommandType
    {
        Get,
        Update,
        Insert,
        Delete
    }

    public enum ViewNotificationTypes
    {
        success,
        error,
        notification
    }

    /// <summary>
    /// Type of translation to be used for generating resources and category of system translate
    /// </summary>
    public enum SystemTranslateTypes
    {
        DataAnnotations,
        ControllerMessages,
        ViewsAndContents,
        PageTitle,
        NavigationMap
    }

    public enum SystemTranslateSystemTypes
    {
        AnnotationDisplayName,
        ControllerMessages,
        ViewsAndContents,
        PageTitle,
        AnnotationErrorMessage,
        NavigationMap
    }

    public enum NavigationMapTypes
    {
        Url,
        Folder,
        Function
    }

    public enum SupportTicketingStatus
    {
        Open,
        Close
    }

    public enum MessageGroupTypes
    {
        Public,
        Private
    }

    public enum SchedulerPlanTypes
    {
        OneTime,
        Recurring
    }

    public enum SchedulerPlanFrequency
    {
        Daily,
        Weekly,
        Monthly
    }

    public enum SchedulerPlanDailyFrequence
    {
        OccursOnce,
        OccursEvery
    }

    public enum SchedulerPlanDailyEveryTimeTypes
    {
        Seconds,
        Minutes,
        Hours
    }

    public enum SchedulerActionTypes
    {
        ApiCall,
        ExecuteQuery
    }

    public enum SystemRouteTypes
    {
        Read,
        Delete,
        Create,
        GetUpdate,
        PostUpdate,
        Print,
        Export,
        Email,
        Execute,
        Other
    }

    public enum SystemPermissionTypes
    {
        Read,
        Delete,
        Create,
        GetUpdate,
        PostUpdate,
        Print,
        Export,
        Email,
        Execute,
        Other,
        Full,
        Deny,
        NotSet // used only in user permission
    }

    public enum PermissionVMRelationType
    {
        Module,
        Submodule,
        Function,
        Model,
        ModelProperty
    }

    public enum StandardSearchFormInputType
    {
        text,
        password,
        number,
        radio,
        checkbox,
        select,
        multipleSelect,
        date,
        datetime,
        textarea
    }

    public enum SystemModelPropertyRelationType
    {
        None,
        One,
        Many,
        Enum,
        EnumList
    }

    public enum AdvancedSearchGlue
    {
        Initial,
        And,
        Or
    }

    public enum AdvancedSearchTypes
    {
        Equals,
        Contains,
        StartWith,
        EndWith
    }

    public enum ChangeTrackerState
    {
        None,
        Edited,
        Created,
        Deleted
    }

    public enum WorkflowStepDataPropType
    {
        MetaData,
        PrimaryKey,
        RowId
    }

    public enum WorkflowStepStatus
    {
        InProgress,
        Approve,
        Reject,
        Return
    }

    public enum WorkflowMessageType
    {
        Workflow,
        Reply,
        Forward
    }

    public enum WorkflowSystemicCategory
    {
        Inbox,
        Sent,
        Deleted,
        SentMails,
        FunctionRowId,
        MessageCategoryRowId
    }

    public enum SystemAttachmentType
    {
        WorkflowMessage,
        SystemMail
    }

    public enum EmailReceiverType
    {
        To,
        CC,
        BCC
    }

    public enum SystemCompanyMailType
    {
        Public
    }

    public enum InlineEditDataType
    {
        Text,
        Bool,
        Enum,
        Date,
        Number
    }

    public enum DistributedCacheIds
    {
        ClientSideTranslates,
        SystemModels,
        SystemEnums,
        ActivityTracker
    }

    public enum MemoryCacheIds
    {
        UserProfile,
        NavigationMap,
        NavigationMapTypes,
        UserPermissionTree,
        UserPermissionModels,
        SecurityRouteWithFunction,
        UserProfileList,
        SystemSearchModel,
        SystemModulesWithSubmoduleAndFunctions
    }

    public enum SmsTemplateType
    {
        Confirmation
    }

    public enum SystemLogEventType
    {
        //debug
        GenerateItems = 1000,

        //information
        ListItems = 1001,
        GetItem = 1002,
        AddItem = 1003,
        UpdateItem = 1004,
        DeleteItem = 1005,

        ActionExecuting = 1100,
        ActionExecuted = 1101,

        //fatal
        TestItem = 3000,


        //fatal
        GetItemNotFound = 4000,
        UpdateItemNotFound = 4001,
        DeleteItemNotFound = 4002,

        //error
        DatabaseException = 5000
    }

    public enum SystemDatabaseViewType
    {
        SqlServer,
        MongoDB
    }

    public enum ViewEngineType
    {
        Form,
        Table
    }

    public enum ViewEngineDataCacheLocation
    {
        None,
        ViewData,
        Model
    }

    public enum SheetDataFormatEnum
    {
        String,
        Integer,
        Number
    }

    public enum SheetTextWrapEnum
    {
        Truncation,
        Overflow,
        WordWrap
    }

    public enum SystemReportDatabaseType
    {
        Sql,
        Mongo,
        Excel
    }

    public enum SystemReportType
    {
        DataSheet
    }

    public enum SystemReportDataType
    {
        Query,
        StoredProcedures,
        Model
    }

    public enum SystemReportParameterType
    {
        List,
        Numberbox,
        Datepicker,
        Lookup,
        Textbox
    }

    public enum ExpressionOperatorComparer
    {
        Contains,
        StartsWith,
        EndsWith,
        Equals = ExpressionType.Equal,
        GreaterThan = ExpressionType.GreaterThan,
        GreaterThanOrEqual = ExpressionType.GreaterThanOrEqual,
        LessThan = ExpressionType.LessThan,
        LessThanOrEqual = ExpressionType.LessThanOrEqual,
        NotEqual = ExpressionType.NotEqual,
        IsNullOrWhiteSpace
    }

    public enum ReportFilterOperator
    {
        Contains,
        StartsWith,
        EndsWith,
        Equals,
        GreaterThan,
        GreaterThanOrEqual,
        LessThan,
        LessThanOrEqual
    }

    public enum ExpressionHasDatePart
    {
        Year,
        Month,
        Day
    }
}
