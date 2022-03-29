using MES.Application.Library.Enums;
using System;

namespace MES.Domain.Views
{
    public class SchedulerActionPlanView
    {
        public long Id { get; set; }
        public string ActionRowId { get; set; }
        public string PlanRowId { get; set; }
        public string ActionName { get; set; }
        public string PlanName { get; set; }
        public SchedulerActionTypes ActionType { get; set; }
        public DateTime? LastRun { get; set; }
        public bool ActionIsActive { get; set; }
        public bool PlanIsActive { get; set; }
    }

//    @"Create View SchedulerActionPlanView
//    AS
//SELECT        dbo.SchedulerActionPlan.Id, dbo.SchedulerAction.RowId AS ActionRowId, dbo.SchedulerPlan.RowId AS PlanRowId, dbo.SchedulerAction.ActionName, dbo.SchedulerAction.ActionType, 
//                         dbo.SchedulerAction.IsActive AS ActionIsActive, dbo.SchedulerPlan.IsActive AS PlanIsActive, dbo.SchedulerActionPlan.LastRun, dbo.SchedulerPlan.Title AS PlanName
//FROM            dbo.SchedulerAction INNER JOIN
//                         dbo.SchedulerActionPlan ON dbo.SchedulerAction.Id = dbo.SchedulerActionPlan.SchedulerActionId INNER JOIN
//                         dbo.SchedulerPlan ON dbo.SchedulerActionPlan.SchedulerPlanId = dbo.SchedulerPlan.Id"
}
