using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;

namespace MES.Infra.Data.MongoClient.ViewModels
{
    public class LogMonitorViewModel
    {
        public List<LogMonitorMasterViewModel> Data { get; set; }
        public long TotalItemCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int LastPage { get; set; }
    }

    public class LogMonitorMasterViewModel
    {
        public string Id { get; set; }
        public string PropertyId { get; set; }
        public string Level { get; set; }
        public DateTime UtcTimeStamp { get; set; }
        public string RenderedMessage { get; set; }
        public SystemLogEventType EventType { get; set; }
        public string UserId { get; set; }
        public string UserFullname { get; set; }
        public string ActionId { get; set; }
        public long FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public long ModuleId { get; set; }
        public string ModuleName { get; set; }
    }
}
