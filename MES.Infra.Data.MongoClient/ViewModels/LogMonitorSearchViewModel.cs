using MES.Application.Library.Enums;
using MES.Infra.Data.MongoClient.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Infra.Data.MongoClient.ViewModels
{
    public class LogMonitorSearchViewModel
    {
        public string UserFullname { get; set; }
        public DateTime UtcTimeStamp { get; set; }

        [EnumDataType(typeof(SystemLogEventType))]
        public SystemLogEventType EventType { get; set; }
        public string FunctionName { get; set; }
        public string SubModuleName { get; set; }
        public string ModuleName { get; set; }
    }
}
