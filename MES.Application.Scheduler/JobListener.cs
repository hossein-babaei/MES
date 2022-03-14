using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.Scheduler
{
    public class JobListener : IJobListener
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<Job> logger;
        public JobListener() { }
        public JobListener(ILogger<Job> logger, ApplicationDbContext db)
        {
            this.logger = logger;
            this.db = db;
        }


        public string Name { get; set; }

        public Task JobExecutionVetoed(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task JobToBeExecuted(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task JobWasExecuted(IJobExecutionContext context, JobExecutionException jobException, CancellationToken cancellationToken = default)
        {
            //JobDataMap jobMap = context.JobDetail.JobDataMap;
            //var scheduler = context.Scheduler;

            //var planData = (Data.Scheduler.SchedulerPlan)jobMap.Where(o => o.Key == "PlanData").FirstOrDefault().Value;
            //var actionData = (Data.Scheduler.SchedulerAction)jobMap.Where(o => o.Key == "ActionData").FirstOrDefault().Value;
            //var actionPlanData = (Data.Scheduler.SchedulerActionPlan)jobMap.Where(o => o.Key == "ActionPlanData").FirstOrDefault().Value;

            //UpdateLastRunDatetime(actionPlanData.Id);
            //Scheduler.Execute.RefreshJobSchedule(context.Scheduler, planData, actionData, actionPlanData);

            return Task.CompletedTask;
        }
        private void UpdateLastRunDatetime(long actionPlanId)
        {
            db.SchedulerActionPlan.AsNoTracking().Where(o => o.Id == actionPlanId).First().LastRun = DateTime.Now;
            db.SaveChanges();
        }
    }
}
