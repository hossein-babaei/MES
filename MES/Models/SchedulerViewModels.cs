using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Models
{
    public class CreateSchedulerPlanVM
    {
        [Display(Name = "CreateSchedulerVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "CreateSchedulerVM**Frequency")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "CreateSchedulerVM**OneTimeOccurrenceTime")]
        public DateTime? OneTimeOccurrenceTime { get; set; }


        [Display(Name = "CreateSchedulerVM**Weekdays")]
        public string Weekdays { get; set; }


        [Display(Name = "CreateSchedulerVM**DayOfMonth")]
        public int DayOfMonth { get; set; }

        [Display(Name = "CreateSchedulerVM**OfEveryMonth")]
        public int OfEveryMonth { get; set; }


        [Display(Name = "CreateSchedulerVM**DailyFrequenceType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte DailyFrequenceType { get; set; } = (byte)SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "CreateSchedulerVM**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "CreateSchedulerVM**DailyEveryTime")]
        public string DailyEveryTime { get; set; }

        [Display(Name = "CreateSchedulerVM**DailyEveryType")]
        public byte DailyEveryType { get; set; } = (byte)SchedulerPlanDailyEveryTimeTypes.Hours;

        [Display(Name = "CreateSchedulerVM**DailyEveryStartingAtTime")]
        public string DailyEveryStartingAtTime { get; set; }

        [Display(Name = "CreateSchedulerVM**DailyEveryEndingAtTime")]
        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "CreateSchedulerVM**StartDate")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public DateTime StartDate { get; set; }

        [Display(Name = "CreateSchedulerVM**EndDate")]
        public DateTime? EndDate { get; set; }
    }
}
