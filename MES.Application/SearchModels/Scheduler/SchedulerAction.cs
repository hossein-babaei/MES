using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    [SearchModelPath("/Scheduler/SchedulerAction_Search", "")]
    public class SchedulerActionSearchModel
    {
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
    }
}
