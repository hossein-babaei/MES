using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    [SearchModelPath("/Scheduler/SchedulerActionPlan_Search", "")]
    public class SchedulerActionPlanSearchModel
    {
        public long Id { get; set; }
        public string ActionRowId { get; set; }
        public string PlanRowId { get; set; }
        public string ActionName { get; set; }

        [SelectedByDefaultForSearch]
        public string PlanName { get; set; }

        [EnumDataType(typeof(SchedulerActionTypes))]
        public SchedulerActionTypes ActionType { get; set; }
        public DateTime? LastRun { get; set; }
        public bool IsActive { get; set; }
    }
}
