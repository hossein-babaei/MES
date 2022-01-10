using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.Library.Models
{
    public class ActivityTrackingModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string ClientPageId { get; set; }

        [Display(Name = "ActivityTrackingModel**IpAddress")]
        public string IpAddress { get; set; }

        [Display(Name = "ActivityTrackingModel**DeviceName")]
        public string DeviceName { get; set; }

        [Display(Name = "ActivityTrackingModel**Controller")]
        public string Controller { get; set; }

        [Display(Name = "ActivityTrackingModel**Action")]
        public string Action { get; set; }

        [Display(Name = "ActivityTrackingModel**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "ActivityTrackingModel**Time")]
        public DateTime DateTime { get; set; } = DateTime.Now;

        [Display(Name = "ActivityTrackingModel**IsActive")]
        public bool IsActive { get; set; }
    }
}
