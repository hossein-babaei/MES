using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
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
        [EnumDataType(typeof(WorkflowStepDataPropType))]
        public WorkflowStepDataPropType PropertyType { get; set; }

        [Display(Name = "WorkflowStepData**WorkflowStepId")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long WorkflowStepId { get; set; }
        public WorkflowStep WorkflowStep { get; set; }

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
