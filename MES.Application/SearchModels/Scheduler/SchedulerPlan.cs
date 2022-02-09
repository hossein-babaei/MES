using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.Scheduler
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SchedulerPlan
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SchedulerPlan**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "SchedulerPlan**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; } = SchedulerPlanTypes.OneTime;

        [Display(Name = "SchedulerPlan**Frequency")]
        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; } = SchedulerPlanFrequency.Daily;

        [Display(Name = "SchedulerPlan**RecursEvery")]
        public int RecursEvery { get; set; }

        [Display(Name = "SchedulerPlan**Type")]

        public DateTime? OneTimeOccurrenceTime { get; set; }


        public string Weekdays { get; set; }


        public int DayOfMonth { get; set; } // day {DayOfMonth} of every {RecursEvery} month(s)


        [Display(Name = "SchedulerPlan**DailyFrequenceType")]
        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;

        public int DailyOnceTime { get; set; } //h * 60 + m


        public int DailyEveryTime { get; set; }

        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;

        public int DailyEveryStartingAtTime { get; set; } //h * 60 + m

        public int DailyEveryEndingAtTime { get; set; } //h * 60 + m


        [Display(Name = "SchedulerPlan**StartDate")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Display(Name = "SchedulerPlan**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = true;

        public ICollection<SchedulerActionPlan> SchedulerActionPlans_SchedulerPlanId { get; set; }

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
