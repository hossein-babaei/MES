using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.Scheduler
{
    [SearchModelPath("/Scheduler/SchedulerPlan_Search", "")]
    public class SchedulerPlanSearchModel
    {
        [SelectedByDefaultForSearch]
        public string Title { get; set; }

        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; }

        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
