using MES.Application.Library.Enums;
using MES.Application.Scheduler.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
//using Microsoft.EntityFrameworkCore.Infrastructure;
//using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.Application.Scheduler
{
    public class Job : IJob
    {
        private readonly ILogger<Job> logger;


        public Job(ILogger<Job> logger)
        {
            this.logger = logger;
        }

        public Task Execute(IJobExecutionContext context)
        {
            JobDataMap jobMap = context.JobDetail.JobDataMap;
            var scheduler = context.Scheduler;

            var planData = (SchedulerPlan)jobMap.Where(o => o.Key == "PlanData").FirstOrDefault().Value;
            var actionData = (SchedulerAction)jobMap.Where(o => o.Key == "ActionData").FirstOrDefault().Value;
            var actionPlanData = (SchedulerActionPlan)jobMap.Where(o => o.Key == "ActionPlanData").FirstOrDefault().Value;

            try
            {
                using var db = new Context.SchedulerContext();

                if (actionData.ActionType == (byte)SchedulerActionTypes.ApiCall)
                    using (var httpClient = new HttpClient())
                        httpClient.GetAsync($"{actionData.BaseUrl}{actionData.QueryString}");


                else if (actionData.ActionType == SchedulerActionTypes.ExecuteQuery)
                    db.Database.ExecuteSqlRaw(actionData.QueryString);


                UpdateLastRunDatetime(actionPlanData.Id);

            }
            catch (Exception)
            {

            }

            if (planData.Type == (byte)SchedulerPlanTypes.OneTime && planData.OneTimeOccurrenceTime <= DateTime.Now)
            {
                UpdatePlanAsInactive(actionPlanData.SchedulerPlanId);
                Scheduler.Execute.RemoveJob(scheduler, actionData.ActionName, actionPlanData.Id);
                return Task.CompletedTask;
            }

            Scheduler.Execute.RefreshJobSchedule(context.Scheduler, planData, actionData, actionPlanData);
            return Task.CompletedTask;
        }
        private void UpdateLastRunDatetime(long actionPlanId)
        {
            using var db = new Context.SchedulerContext();
            db.SchedulerActionPlan.Where(o => o.Id == actionPlanId).First().LastRun = DateTime.Now;
            db.SaveChanges();
        }
        private void UpdatePlanAsInactive(long planId)
        {
            using var db = new Context.SchedulerContext();
            db.SchedulerPlan.Where(o => o.Id == planId).First().IsActive = false;
            db.SaveChanges();
        }

    }
}
