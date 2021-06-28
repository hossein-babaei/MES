using MES.Data;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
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
            
            return Task.CompletedTask;
        }
    }
}
