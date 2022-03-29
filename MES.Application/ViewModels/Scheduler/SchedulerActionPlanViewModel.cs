using MES.Application.Library.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.Scheduler
{
    public class SchedulerActionPlanViewModel
    {
        public long Id { get; set; }
        public DateTime? LastRun { get; set; }
        public long SchedulerActionId { get; set; }
        public long SchedulerPlanId { get; set; }
        public string RowId { get; set; }
    }

    public class SchedulerActionPlanManagementViewModel
    {
        public long Id { get; set; }
        public string ActionRowId { get; set; }
        public string PlanRowId { get; set; }

        [Display(Name = "SchedulerActionPlanManagementViewModel**ActionName")]
        public string ActionName { get; set; }

        [Display(Name = "SchedulerActionPlanManagementViewModel**PlanName")]
        public string PlanName { get; set; }

        [Display(Name = "SchedulerActionPlanManagementViewModel**ActionType")]
        public SchedulerActionTypes ActionType { get; set; }

        [Display(Name = "SchedulerActionPlanManagementViewModel**LastRun")]
        public DateTime? LastRun { get; set; }

        [Display(Name = "SchedulerActionPlanManagementViewModel**IsActive")]
        public bool IsActive { get; set; }
    }
}
