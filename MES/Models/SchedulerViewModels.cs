using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Models
{
    public class EditSchedulerPlanVM
    {
        [Required]
        public string RowId { get; set; }

        [Display(Name = "EditSchedulerPlanVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "EditSchedulerPlanVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "EditSchedulerPlanVM**Frequency")]
        public byte Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "EditSchedulerPlanVM**OneTimeOccurrenceDate")]
        public string OneTimeOccurrenceDate { get; set; }

        [Display(Name = "EditSchedulerPlanVM**OneTimeOccurrenceTime")]
        public string OneTimeOccurrenceTime { get; set; }

        [Display(Name = "EditSchedulerPlanVM**RecursEvery")]
        public int RecursEvery { get; set; }


        [Display(Name = "EditSchedulerPlanVM**Weekdays")]
        public string Weekdays { get; set; }


        [Display(Name = "EditSchedulerPlanVM**DayOfMonth")]
        public int DayOfMonth { get; set; }


        [Display(Name = "EditSchedulerPlanVM**DailyFrequenceType")]
        public byte DailyFrequenceType { get; set; } = (byte)SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "EditSchedulerPlanVM**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "EditSchedulerPlanVM**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "EditSchedulerPlanVM**DailyEveryType")]
        public byte DailyEveryType { get; set; } = (byte)SchedulerPlanDailyEveryTimeTypes.Hours;

        [Display(Name = "EditSchedulerPlanVM**DailyEveryStartingAtTime")]
        public string DailyEveryStartingAtTime { get; set; }

        [Display(Name = "EditSchedulerPlanVM**DailyEveryEndingAtTime")]
        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "EditSchedulerPlanVM**StartDate")]
        public string StartDate { get; set; }

        [Display(Name = "EditSchedulerPlanVM**EndDate")]
        public string EndDate { get; set; }

        [Display(Name = "EditSchedulerPlanVM**IsActive")]
        public bool IsActive { get; set; }
    }

    public class CreateSchedulerPlanVM
    {
        [Display(Name = "CreateSchedulerPlanVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "CreateSchedulerPlanVM**Frequency")]
        public byte Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "CreateSchedulerPlanVM**OneTimeOccurrenceDate")]
        public string OneTimeOccurrenceDate { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**OneTimeOccurrenceTime")]
        public string OneTimeOccurrenceTime { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**RecursEvery")]
        public int RecursEvery { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**Weekdays")]
        public string Weekdays { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**DayOfMonth")]
        public int DayOfMonth { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**DailyFrequenceType")]
        public byte DailyFrequenceType { get; set; } = (byte)SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "CreateSchedulerPlanVM**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**DailyEveryType")]
        public byte DailyEveryType { get; set; } = (byte)SchedulerPlanDailyEveryTimeTypes.Hours;

        [Display(Name = "CreateSchedulerPlanVM**DailyEveryStartingAtTime")]
        public string DailyEveryStartingAtTime { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**DailyEveryEndingAtTime")]
        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**StartDate")]
        public string StartDate { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**EndDate")]
        public string EndDate { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**IsActive")]
        public bool IsActive { get; set; }
    }
}
