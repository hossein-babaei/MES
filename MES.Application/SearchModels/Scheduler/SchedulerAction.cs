using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.Scheduler
{
    [Index(nameof(RowId), IsUnique = true)]
    public class SchedulerAction
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SchedulerAction**BaseUrl")]
        public string BaseUrl { get; set; }

        [Display(Name = "SchedulerAction**ActionName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string ActionName { get; set; }

        [Display(Name = "SchedulerAction**QueryString")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string QueryString { get; set; }

        [Display(Name = "SchedulerAction**IsActive")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsActive { get; set; } = false;

        [Display(Name = "SchedulerAction**IsSystemic")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool IsSystemic { get; set; } = false;

        [Display(Name = "SchedulerAction**ActionType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public byte ActionType { get; set; } = (byte)SchedulerActionTypes.ApiCall;

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }


        public ICollection<SchedulerActionPlan> SchedulerActionPlans_SchedulerActionId { get; set; }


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
