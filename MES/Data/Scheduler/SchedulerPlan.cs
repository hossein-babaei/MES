using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Data.Scheduler
{
    [Index(nameof(RowId))]
    public class SchedulerPlan
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SchedulerPlan**Title")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SchedulerPlan**LastRun")]
        public DateTime? LastRun { get; set; }

        [Display(Name = "SchedulerPlan**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "SchedulerPlan**Frequency")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "SchedulerPlan**RecursEvery")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int RecursEvery { get; set; }

        [Display(Name = "SchedulerPlan**Type")]

        public DateTime? OneTimeOccurrenceTime { get; set; }


        public string Weekdays { get; set; }


        public int DayOfMonth { get; set; } // day {DayOfMonth} of every {RecursEvery} month(s)


        [Display(Name = "SchedulerPlan**DailyFrequenceType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte DailyFrequenceType { get; set; } = (byte)SchedulerPlanDailyFrequence.OccursOnce;

        public string DailyOnceTime { get; set; }


        public int DailyEveryTime { get; set; }

        public byte DailyEveryType { get; set; } = (byte)SchedulerPlanDailyEveryTimeTypes.Hours;

        public int DailyEveryStartingAtTime { get; set; } //h * 60 + m

        public int DailyEveryEndingAtTime { get; set; }


        [Display(Name = "SchedulerPlan**StartDate")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ICollection<SchedulerActionPlan> SchedulerActionPlans { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
