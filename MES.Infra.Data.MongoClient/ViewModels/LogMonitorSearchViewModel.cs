using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using System;

namespace MES.Infra.Data.MongoClient.ViewModels
{
    public class LogMonitorSearchViewModel
    {
        public SystemUser UserId { get; set; }
        public DateTime UtcTimeStamp { get; set; }
        public SystemLogEventType EventType { get; set; }
        public SystemFunction FunctionId { get; set; }
        public SystemSubModule SubModuleId { get; set; }
        public SystemModule ModuleId { get; set; }
    }
}
