using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Data.Scheduler
{
    [Index(nameof(RowId))]
    public class SchedulerPlan
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SchedulerPlan**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "SchedulerPlan**Frequency")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "SchedulerPlan**Type")]

        public DateTime? OneTimeOccurrenceTime { get; set; }


        public string Weekdays { get; set; }


        public int DayOfMonth { get; set; }

        public int OfEveryMonth { get; set; }


        [Display(Name = "SchedulerPlan**Frequency")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte DailyFrequenceType { get; set; } = (byte)SchedulerPlanDailyFrequence.OccursOnce;

        public string DailyOnceTime { get; set; }


        public string DailyEveryTime { get; set; }

        public byte DailyEveryType { get; set; } = (byte)SchedulerPlanDailyEveryTimeType.Hours;

        public string DailyEveryStartingAtTime { get; set; }

        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "SchedulerPlan**StartDate")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string CronExpression { get; set; }

        [Display(Name = "SchedulerPlan**SchedulerAction")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long SchedulerActionId { get; set; }
        public SchedulerAction SchedulerAction { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
