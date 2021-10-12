using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId))]
    public class WorkflowStepData
    {
        [Key]
        public long Id { get; set; }

        [Display(Name = "WorkflowStepData**PropertyName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string PropertyName { get; set; }

        [Display(Name = "WorkflowStepData**PropertyValue")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public string PropertyValue { get; set; }

        [Display(Name = "WorkflowStepData**PropertyType")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public WorkflowStepDataPropType PropertyType { get; set; }

        [StringLength(36)]
        public string RowId { get; set; } = Guid.NewGuid().ToString();

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
