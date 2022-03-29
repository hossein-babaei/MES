using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.Scheduler
{
    public class SchedulerPlanViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SchedulerPlanViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SchedulerPlanViewModel**Type")]
        public SchedulerPlanTypes Type { get; set; }

        [Display(Name = "SchedulerPlanViewModel**Frequency")]
        public SchedulerPlanFrequency Frequency { get; set; }
        public int RecursEvery { get; set; }
        public DateTime? OneTimeOccurrenceTime { get; set; }
        public string Weekdays { get; set; }
        public int DayOfMonth { get; set; } // day {DayOfMonth} of every {RecursEvery} month(s)
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; }
        public int DailyOnceTime { get; set; } //h * 60 + m
        public int DailyEveryTime { get; set; }
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; }
        public int DailyEveryStartingAtTime { get; set; } //h * 60 + m
        public int DailyEveryEndingAtTime { get; set; } //h * 60 + m
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Display(Name = "SchedulerPlanViewModel**IsActive")]
        public bool IsActive { get; set; } = true;
        public string RowId { get; set; }
    }

    public class SchedulerPlanManagementViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SchedulerPlanManagementViewModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SchedulerPlanManagementViewModel**Type")]
        public SchedulerPlanTypes Type { get; set; }

        [Display(Name = "SchedulerPlanManagementViewModel**Frequency")]
        public SchedulerPlanFrequency Frequency { get; set; }

        [Display(Name = "SchedulerPlanManagementViewModel**IsActive")]
        public bool IsActive { get; set; } = true;
        public string RowId { get; set; }
    }

    public class CreateSchedulerPlanViewModel
    {
        [Display(Name = "CreateSchedulerPlanViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; } = SchedulerPlanTypes.OneTime;

        [Display(Name = "CreateSchedulerPlanViewModel**Frequency")]
        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; } = SchedulerPlanFrequency.Daily;

        [Display(Name = "CreateSchedulerPlanViewModel**OneTimeOccurrenceDate")]
        public string OneTimeOccurrenceDate { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**OneTimeOccurrenceTime")]
        public string OneTimeOccurrenceTime { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**RecursEvery")]
        public int RecursEvery { get; set; }


        [Display(Name = "CreateSchedulerPlanViewModel**Weekdays")]
        public string Weekdays { get; set; }


        [Display(Name = "CreateSchedulerPlanViewModel**DayOfMonth")]
        public int DayOfMonth { get; set; }


        [Display(Name = "CreateSchedulerPlanViewModel**DailyFrequenceType")]
        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "CreateSchedulerPlanViewModel**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "CreateSchedulerPlanViewModel**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**DailyEveryType")]
        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;

        [Display(Name = "CreateSchedulerPlanViewModel**DailyEveryStartingAtTime")]
        public string DailyEveryStartingAtTime { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**DailyEveryEndingAtTime")]
        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "CreateSchedulerPlanViewModel**StartDate")]
        public string StartDate { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**EndDate")]
        public string EndDate { get; set; }

        [Display(Name = "CreateSchedulerPlanViewModel**IsActive")]
        public bool IsActive { get; set; }
    }

    public class EditSchedulerPlanViewModel
    {
        [Required]
        public string RowId { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "EditSchedulerPlanViewModel**Frequency")]
        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

        [Display(Name = "EditSchedulerPlanViewModel**OneTimeOccurrenceDate")]
        public string OneTimeOccurrenceDate { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**OneTimeOccurrenceTime")]
        public string OneTimeOccurrenceTime { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**RecursEvery")]
        public int RecursEvery { get; set; }


        [Display(Name = "EditSchedulerPlanViewModel**Weekdays")]
        public string Weekdays { get; set; }


        [Display(Name = "EditSchedulerPlanViewModel**DayOfMonth")]
        public int DayOfMonth { get; set; }


        [Display(Name = "EditSchedulerPlanViewModel**DailyFrequenceType")]
        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "EditSchedulerPlanViewModel**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "EditSchedulerPlanViewModel**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**DailyEveryType")]
        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;

        [Display(Name = "EditSchedulerPlanViewModel**DailyEveryStartingAtTime")]
        public string DailyEveryStartingAtTime { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**DailyEveryEndingAtTime")]
        public string DailyEveryEndingAtTime { get; set; }


        [Display(Name = "EditSchedulerPlanViewModel**StartDate")]
        public string StartDate { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**EndDate")]
        public string EndDate { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**IsActive")]
        public bool IsActive { get; set; }

        [Display(Name = "EditSchedulerPlanViewModel**SelectedeActionIds")]
        public string SelectedActionIds { get; set; }
        public List<SchedulerActionViewModel> SchedulerActions { get; set; }
    }

    public class SchedulerPlanFilterViewModel
    {
        public string Title { get; set; }
        public string RowId { get; set; }
        public SchedulerPlanTypes Type { get; set; }
        public SchedulerPlanFrequency Frequency { get; set; }
    }
}
