using MES.Application.Library.Attributes;
using MES.Domain.Models.WorkflowProcess;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Domain.Models.Workflow
{
    [Index(nameof(RowId), IsUnique = true)]
    [Index(new string[] { nameof(DataRowId), nameof(WorkflowInfoId) }, IsUnique = true)]
    [Index(new string[] { nameof(DataRowId), nameof(WorkflowProcessTemplateId) }, IsUnique = true)]

    public class WorkflowTempInfo
    {
        [Key]
        [Display(Name = "WorkflowTempInfo**Id")]
        public long Id { get; set; }

        [Required]
        [Display(Name = "WorkflowTempInfo**DataRowId")]
        public string DataRowId { get; set; }

        [Required]
        [ForeignKey(nameof(WorkflowProcessTemplate))]
        [Display(Name = "WorkflowTempInfo**WorkflowProcessTemplateId")]
        public long WorkflowProcessTemplateId { get; set; }
        public WorkflowProcessTemplate WorkflowProcessTemplate { get; set; }

        [Required]
        [ForeignKey(nameof(WorkflowInfo))]
        [Display(Name = "WorkflowTempInfo**WorkflowInfoId")]
        public long WorkflowInfoId { get; set; }
        public WorkflowInfo WorkflowInfo { get; set; }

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
