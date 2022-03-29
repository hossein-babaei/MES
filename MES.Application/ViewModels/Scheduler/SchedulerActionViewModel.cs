using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.Scheduler
{
    public class SchedulerActionViewModel
    {
        [Display(Name = "SchedulerActionViewModel**Id")]
        public long Id { get; set; }
        public string BaseUrl { get; set; }

        [Display(Name = "SchedulerActionViewModel**ActionName")]
        public string ActionName { get; set; }
        public string QueryString { get; set; }

        [Display(Name = "SchedulerActionViewModel**IsActive")]
        public bool IsActive { get; set; }

        [Display(Name = "SchedulerActionViewModel**IsSystemic")]
        public bool IsSystemic { get; set; }
        public SchedulerActionTypes ActionType { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }

    public class CreateSchedulerActionViewModel
    {
        [Display(Name = "CreateSchedulerActionViewModel**SelectedPlansId")]
        public string SelectedPlansId { get; set; }

        [Display(Name = "CreateSchedulerActionViewModel**BaseUrl")]
        public string BaseUrl { get; set; }

        [Display(Name = "CreateSchedulerActionViewModel**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ActionName { get; set; }

        [Display(Name = "CreateSchedulerActionViewModel**QueryString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string QueryString { get; set; }

        [Display(Name = "CreateSchedulerActionViewModel**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "CreateSchedulerActionViewModel**IsSystemic")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsSystemic { get; set; } = false;

        [Display(Name = "CreateSchedulerActionViewModel**ActionType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SchedulerActionTypes ActionType { get; set; } = SchedulerActionTypes.ApiCall;
    }

    public class EditSchedulerActionViewModel
    {
        public string RowId { get; set; }

        public List<SchedulerPlanViewModel> SchedulerPlans { get; set; }

        [Display(Name = "EditSchedulerActionViewModel**SelectedPlansId")]
        public string SelectedPlansId { get; set; }

        [Display(Name = "EditSchedulerActionViewModel**BaseUrl")]
        public string BaseUrl { get; set; }

        [Display(Name = "EditSchedulerActionViewModel**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ActionName { get; set; }

        [Display(Name = "EditSchedulerActionViewModel**QueryString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string QueryString { get; set; }

        [Display(Name = "EditSchedulerActionViewModel**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "EditSchedulerActionViewModel**IsSystemic")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsSystemic { get; set; } = false;

        [Display(Name = "EditSchedulerActionViewModel**ActionType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public SchedulerActionTypes ActionType { get; set; } = SchedulerActionTypes.ApiCall;
    }

    public class SchedulerReportViewModel
    {
        [Display(Name = "SchedulerReportViewModel**Title")]

        public string Title { get; set; }

        [Display(Name = "SchedulerReportViewModel**NextRunDateTime")]
        public DateTime NextRunDateTime { get; set; }
    }

    public class RelatedActionViewModel
    {
        public string Name { get; set; }
        public SchedulerActionTypes Type { get; set; }
        public string Status { get; set; }
    }

    public class SchedulerActionFilterViewModel
    {
        public string ActionName { get; set; }
        public string RowId { get; set; }
        public SchedulerActionTypes ActionType { get; set; }
        public bool IsActive { get; set; }
    }
}
