using MES.Data;
using MES.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
//using Microsoft.EntityFrameworkCore.Infrastructure;
//using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace MES.Scheduler
{
    public class Job : IJob
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<Job> logger;


        public Job(ILogger<Job> logger, ApplicationDbContext db)
        {
            this.logger = logger;
            this.db = db;
        }

        public Task Execute(IJobExecutionContext context)
        {
            JobDataMap jobMap = context.JobDetail.JobDataMap;
            var scheduler = context.Scheduler;

            var planData = (Data.Scheduler.SchedulerPlan)jobMap.Where(o => o.Key == "PlanData").FirstOrDefault().Value;
            var actionData = (Data.Scheduler.SchedulerAction)jobMap.Where(o => o.Key == "ActionData").FirstOrDefault().Value;
            var actionPlanData = (Data.Scheduler.SchedulerActionPlan)jobMap.Where(o => o.Key == "ActionPlanData").FirstOrDefault().Value;

            try
            {
                if (actionData.ActionType == (byte)SchedulerActionTypes.ApiCall)
                    using (var httpClient = new HttpClient())
                    {
                        httpClient.GetAsync($"{actionData.BaseUrl}{actionData.QueryString}");
                    }

                else if (actionData.ActionType == (byte)SchedulerActionTypes.ExecuteQuery)
                {
                    db.Database.ExecuteSqlRaw(actionData.QueryString);
                }
                UpdateLastRunDatetime(actionPlanData.Id);


            }
            catch (Exception ex)
            {

                return Task.FromException(ex);
            }

            Scheduler.Execute.RefreshJobSchedule(context.Scheduler, planData, actionData, actionPlanData);
            return Task.CompletedTask;
        }
        private void UpdateLastRunDatetime(long actionPlanId)
        {
            db.SchedulerActionPlan.AsNoTracking().Where(o => o.Id == actionPlanId).First().LastRun = DateTime.Now;
            db.SaveChanges();
        }

    }
}
