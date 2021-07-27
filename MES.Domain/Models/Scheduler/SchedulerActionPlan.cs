using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.Scheduler
{
    [Index(nameof(RowId))]
    public class SchedulerActionPlan
    {
        [Key]
        public long Id { get; set; }

        public DateTime? LastRun { get; set; }

        public long SchedulerActionId { get; set; }
        public SchedulerAction SchedulerAction { get; set; }

        public long SchedulerPlanId { get; set; }
        public SchedulerPlan SchedulerPlan { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
