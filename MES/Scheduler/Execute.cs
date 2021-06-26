using MES.Data;
using Quartz;
using System.Threading.Tasks;

namespace MES.Scheduler
{
    public static class Execute
    {

        public static async Task Run(ISchedulerFactory scheduler, ApplicationDbContext db)
        {
            // get a scheduler
            IScheduler sched = await scheduler.GetScheduler();

            // define the job and tie it to our HelloJob class

            IJobDetail job = JobBuilder.Create<Job>()
                .WithIdentity("myJob", "group1")
                .RequestRecovery()
                .Build();

            // Trigger the job to run now, and then every 40 seconds
            ITrigger trigger = TriggerBuilder.Create()
              .WithIdentity("myTrigger", "group1")
              .StartNow()
              .WithSimpleSchedule(x => x
                  .WithIntervalInSeconds(15)
                  .RepeatForever())
              .Build();

            await sched.ScheduleJob(job, trigger);

            if (!sched.IsStarted)
                await sched.Start();

            sched.ListenerManager.AddJobListener(new JobListener() { Name = "myJob" });
        }
    }
}
