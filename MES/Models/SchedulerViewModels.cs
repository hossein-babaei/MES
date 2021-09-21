using MES.Domain;
using MES.Domain.Enums;
using MES.Domain.Models.Scheduler;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class SchedulerActionPlanVM
    {
        public long Id { get; set; }

        [Display(Name = "SchedulerActionPlanVM**ActionRowId")]
        public string ActionRowId { get; set; }

        [Display(Name = "SchedulerActionPlanVM**PlanRowId")]
        public string PlanRowId { get; set; }

        [Display(Name = "SchedulerActionPlanVM**ActionName")]
        public string ActionName { get; set; }

        [Display(Name = "SchedulerActionPlanVM**PlanName")]
        public string PlanName { get; set; }

        [Display(Name = "SchedulerActionPlanVM**ActionType")]
        public string ActionType { get; set; }

        [Display(Name = "SchedulerActionPlanVM**LastRun")]
        public DateTime? LastRun { get; set; }

        [Display(Name = "SchedulerActionPlanVM**IsActive")]
        public bool IsActive { get; set; }
    }

    public class EditSchedulerActionVM
    {
        public string RowId { get; set; }

        public List<SchedulerPlan> SchedulerPlans { get; set; }

        [Display(Name = "EditSchedulerActionVM**SelectedPlansId")]
        public string SelectedPlansId { get; set; }

        [Display(Name = "EditSchedulerActionVM**BaseUrl")]
        public string BaseUrl { get; set; }

        [Display(Name = "EditSchedulerActionVM**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ActionName { get; set; }

        [Display(Name = "EditSchedulerActionVM**QueryString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string QueryString { get; set; }

        [Display(Name = "EditSchedulerActionVM**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "EditSchedulerActionVM**IsSystemic")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsSystemic { get; set; } = false;

        [Display(Name = "EditSchedulerActionVM**ActionType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte ActionType { get; set; } = (byte)SchedulerActionTypes.ApiCall;
    }

    public class CreateSchedulerActionVM
    {
        [Display(Name = "CreateSchedulerActionVM**SelectedPlansId")]
        public string SelectedPlansId { get; set; }

        [Display(Name = "CreateSchedulerActionVM**BaseUrl")]
        public string BaseUrl { get; set; }

        [Display(Name = "CreateSchedulerActionVM**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ActionName { get; set; }

        [Display(Name = "CreateSchedulerActionVM**QueryString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string QueryString { get; set; }

        [Display(Name = "CreateSchedulerActionVM**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "CreateSchedulerActionVM**IsSystemic")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsSystemic { get; set; } = false;

        [Display(Name = "CreateSchedulerActionVM**ActionType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte ActionType { get; set; } = (byte)SchedulerActionTypes.ApiCall;
    }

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
        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; } = (byte)SchedulerPlanTypes.OneTime;

        [Display(Name = "EditSchedulerPlanVM**Frequency")]
        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; } = (byte)SchedulerPlanFrequency.Daily;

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
        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "EditSchedulerPlanVM**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "EditSchedulerPlanVM**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "EditSchedulerPlanVM**DailyEveryType")]
        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;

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

        [Display(Name = "EditSchedulerPlanVM**SelectedeActionIds")]
        public string SelectedActionIds { get; set; }
        public List<SchedulerAction> SchedulerActions { get; set; }
    }

    public class CreateSchedulerPlanVM
    {
        [Display(Name = "CreateSchedulerPlanVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**Type")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; } = SchedulerPlanTypes.OneTime;

        [Display(Name = "CreateSchedulerPlanVM**Frequency")]
        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; } = SchedulerPlanFrequency.Daily;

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
        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; } = SchedulerPlanDailyFrequence.OccursOnce;

        [Display(Name = "CreateSchedulerPlanVM**DailyOnceTime")]
        public string DailyOnceTime { get; set; }


        [Display(Name = "CreateSchedulerPlanVM**DailyEveryTime")]
        public int DailyEveryTime { get; set; }

        [Display(Name = "CreateSchedulerPlanVM**DailyEveryType")]
        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; } = SchedulerPlanDailyEveryTimeTypes.Hours;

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

    public class SchedulerReportVM
    {
        [Display(Name = "SchedulerReportVM**Title")]

        public string Title { get; set; }

        [Display(Name = "SchedulerReportVM**NextRunDateTime")]
        public DateTime NextRunDateTime { get; set; }
    }
}
