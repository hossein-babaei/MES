using MES.Data;
using MES.Data.Scheduler;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;

namespace MES.Scheduler
{
    public static class Execute
    {
        public static async Task Run(ISchedulerFactory scheduler, ApplicationDbContext db)
        {
            IScheduler sched = await scheduler.GetScheduler();

            var actionPlanData = (from actionPlan in db.SchedulerActionPlan
                                  join plan in db.SchedulerPlan on actionPlan.SchdulerPlanId equals plan.Id
                                  join action in db.SchedulerAction on actionPlan.SchdulerActionId equals action.Id
                                  where action.IsActive && plan.IsActive
                                  select new { Plan = plan, ActionPlan = actionPlan, Action = action }).AsNoTracking();


            foreach (var p in actionPlanData)
            {
                JobDataMap jobDataMap = new();
                jobDataMap.Add("DataMap", actionPlanData);

                IJobDetail job = JobBuilder.Create<Job>()
                    .WithIdentity($"{p.Action.ActionName}_Job", $"{p.ActionPlan.Id}_Group")
                    .UsingJobData(jobDataMap)
                    //.UsingJobData("ActionType",p.Action.ActionType)
                    //.UsingJobData("BaseUrl", p.Action.BaseUrl)
                    //.UsingJobData("QueryString", p.Action.QueryString)
                    //.UsingJobData("ActionType",)
                    .RequestRecovery()
                    .Build();

                ITrigger trigger = TriggerBuilder.Create()
                  .WithIdentity($"{p.Action.ActionName}_Trigger", $"{p.ActionPlan.Id}_Group")
                  .StartNow()
                  .WithSimpleSchedule(x => x
                      .WithInterval(ScheduleHelper.CalculateInterval(p.Plan, p.Plan.LastRun))
                      .WithRepeatCount(0))
                  .Build();

                await sched.ScheduleJob(job, trigger);
                sched.ListenerManager.AddJobListener(new JobListener() { Name = $"{p.Action.ActionName}_Job" });
            }

            if (!sched.IsStarted)
                await sched.Start();

        }


    }
}
