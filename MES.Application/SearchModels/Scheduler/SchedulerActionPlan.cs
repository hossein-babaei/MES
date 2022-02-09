using MES.Application.Library.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SchedulerActionPlan
    {
        [Key]
        public long Id { get; set; }

        public DateTime? LastRun { get; set; }

        [ForeignKey(nameof(SchedulerAction))]
        public long SchedulerActionId { get; set; }
        public SchedulerAction SchedulerAction { get; set; }

        [ForeignKey(nameof(SchedulerPlan))]
        public long SchedulerPlanId { get; set; }
        public SchedulerPlan SchedulerPlan { get; set; }

        [Required]
        [IgnoreProperty]
        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [IgnoreProperty]
        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[] { (byte)DateTime.Now.Ticks };
    }
}
