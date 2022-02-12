using MES.Application.Library.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    public class SchedulerActionSearchModel
    {
        public long Id { get; set; }
        public string BaseUrl { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsSystemic { get; set; } = false;
        public byte ActionType { get; set; } = (byte)SchedulerActionTypes.ApiCall;

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }


        public ICollection<SchedulerActionPlanSearchModel> SchedulerActionPlans_SchedulerActionId { get; set; }
    }
}
