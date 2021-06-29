using MES.Data;
using MES.Data.Scheduler;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Impl.Matchers;
using Quartz.Listener;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;

namespace MES.Scheduler
{
    public class Execute
    {


        public static async Task Run(ISchedulerFactory scheduler, ApplicationDbContext db)
        {

            IScheduler sched = await scheduler.GetScheduler();

            await sched.Clear();

            var actionPlanData = (from actionPlan in db.SchedulerActionPlan
                                  join plan in db.SchedulerPlan on actionPlan.SchedulerPlanId equals plan.Id
                                  join action in db.SchedulerAction on actionPlan.SchedulerActionId equals action.Id
                                  where action.IsActive && plan.IsActive
                                  select new { Plan = plan, ActionPlan = actionPlan, Action = action }).AsNoTracking();

            foreach (var p in actionPlanData)
            {
                AddJob(sched, p.Plan, p.Action, p.ActionPlan);
            }

            if (!sched.IsStarted)
                await sched.Start();

        }

        public static void AddJob(IScheduler scheduler, SchedulerPlan plan, SchedulerAction action, SchedulerActionPlan actionPlan)
        {
            var lastRunDate = actionPlan.LastRun;
            var timeSpan = ScheduleHelper.CalculateInterval(plan, ref lastRunDate);
            JobKey jobKey = new JobKey($"{action.ActionName}_Job", $"{actionPlan.Id}_Group");

            JobDataMap jobDataMap = new();
            jobDataMap.Add("PlanData", plan);
            jobDataMap.Add("ActionData", action);
            jobDataMap.Add("ActionPlanData", actionPlan);

            IJobDetail job = JobBuilder.Create<Job>()
                .WithIdentity(jobKey)
                .UsingJobData(jobDataMap)
                .RequestRecovery()
                .Build();

            ITrigger trigger = TriggerBuilder.Create()
              .WithIdentity($"{action.ActionName}_Trigger", $"{actionPlan.Id}_Group")
              .StartAt(lastRunDate.Value)
              .WithSimpleSchedule(x => x
                  .WithInterval(timeSpan)
                  .WithRepeatCount(0))
              .Build();

            
            scheduler.ScheduleJob(job, trigger);
            //scheduler.ListenerManager.AddJobListener(new JobListener() { Name = $"{action.ActionName}_Job" });
            //scheduler.ListenerManager.AddJobListener<JobListener>(GroupMatcher<JobKey>.GroupEquals(jobKey.Group));
        }

        public static void RemoveJob(IScheduler scheduler, string actionName, long actionPlanId)
        {
            scheduler.DeleteJob(new JobKey($"{actionName}_Job", $"{actionPlanId}_Group"));
        }

        public static void RefreshJobSchedule(IScheduler scheduler, SchedulerPlan plan, SchedulerAction action, SchedulerActionPlan actionPlan)
        {
            RemoveJob(scheduler, action.ActionName, actionPlan.Id);
            AddJob(scheduler, plan, action, actionPlan);
        }

    }
}
