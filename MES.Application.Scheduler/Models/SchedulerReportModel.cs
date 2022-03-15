using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.Scheduler.Models
{
    public class SchedulerReportModel
    {
        [Display(Name = "SchedulerReportModel**Title")]
        public string Title { get; set; }

        [Display(Name = "SchedulerReportModel**NextRunDateTime")]
        public DateTime NextRunDateTime { get; set; }
    }
}
