using MES.Data;
using MES.Data.Scheduler;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Impl.Matchers;
using Quartz.Listener;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using System.Threading.Tasks;
using X.PagedList;

namespace MES.Scheduler
{
    public class Execute
    {

        public static async Task<IPagedList<SchedulerReportVM>> GetAllJobs(IScheduler scheduler, int pageNumber, int pageSize)
        {
            List<SchedulerReportVM> reportVmList = new();
            var jobGroups = scheduler.GetJobGroupNames().Result.OrderBy(a => a);


            foreach (var group in jobGroups.ToPagedListAsync(pageNumber, pageSize).Result.AsParallel())
            {
                var groupMatcher = GroupMatcher<JobKey>.GroupEquals(group);
                var jobKeys = await scheduler.GetJobKeys(groupMatcher);

                foreach (var jobKey in jobKeys.AsParallel())
                {
                    var detail = await scheduler.GetJobDetail(jobKey);
                    var triggers = await scheduler.GetTriggersOfJob(jobKey);
                    foreach (ITrigger trigger in triggers.AsParallel())
                    {
                        DateTimeOffset? nextFireTime = trigger.GetNextFireTimeUtc();
                        if (nextFireTime.HasValue)
                        {
                            reportVmList.Add(new SchedulerReportVM() { Title = detail.Description, NextRunDateTime = nextFireTime.Value.LocalDateTime });
                        }
                    }
                }
            }

            var result = reportVmList.OrderBy(a => a.NextRunDateTime).ThenBy(o => o.Title).ToPagedList(1, pageSize);
            result.TotalItemCount = jobGroups.Count();
            result.PageNumber = pageNumber;
            result.PageCount = (int)Math.Ceiling((decimal)(result.TotalItemCount / pageSize));

            return result;

        }
        public static async Task Run(ISchedulerFactory scheduler, ApplicationDbContext db)
        {
            IScheduler sched = await scheduler.GetScheduler();

            if (!sched.GetJobGroupNames().Result.Any())
            {

                var actionPlanData = (from actionPlan in db.SchedulerActionPlan
                                      join plan in db.SchedulerPlan on actionPlan.SchedulerPlanId equals plan.Id
                                      join action in db.SchedulerAction on actionPlan.SchedulerActionId equals action.Id
                                      where action.IsActive && plan.IsActive
                                      select new { Plan = plan, ActionPlan = actionPlan, Action = action }).AsNoTracking();

                foreach (var p in actionPlanData)
                {
                    if (p.Plan.Type == (byte)SchedulerPlanTypes.OneTime && p.Plan.OneTimeOccurrenceTime <= DateTime.Now)
                        UpdatePlanAsInactive(db, p.Plan.Id);
                    else
                        AddJob(sched, p.Plan, p.Action, p.ActionPlan);
                }

                if (!sched.IsStarted)
                    await sched.Start();

            }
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
                .WithDescription($"{action.ActionName} - {plan.Title}")
                .UsingJobData(jobDataMap)
                .RequestRecovery()
                .Build();

            ITrigger trigger = TriggerBuilder.Create()
              .WithIdentity($"{action.ActionName}_Trigger", $"{actionPlan.Id}_Group")
              .StartAt(lastRunDate.Value)
              .WithDescription($"{action.ActionName} - {plan.Title}")
              .WithSimpleSchedule(x => x
                  .WithInterval(timeSpan)
                  .WithRepeatCount(0))
              .Build();


            scheduler.ScheduleJob(job, trigger);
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
        private static void UpdatePlanAsInactive(ApplicationDbContext db, long planId)
        {
            db.SchedulerPlan.Where(o => o.Id == planId).First().IsActive = false;
        }


    }
}
