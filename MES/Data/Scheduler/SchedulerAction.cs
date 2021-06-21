using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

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


        public SchedulerPlan SchedulerPlan { get; set; }


        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
