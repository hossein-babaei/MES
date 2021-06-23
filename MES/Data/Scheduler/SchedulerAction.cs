using MES.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Data.Scheduler
{
    [Index(nameof(RowId))]
    public class SchedulerAction
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "SchedulerAction**BaseUrl")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string BaseUrl { get; set; }

        [Display(Name = "SchedulerAction**ActionName")]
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


        public ICollection<SchedulerActionPlan> SchedulerActionPlans { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
