using System;

namespace MES.Application.Library.Models
{
    public class ActivityTrackingModel
    {
        public string UserId { get; set; }
        public string IpAddress { get; set; }
        public string DeviceName { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public DateTime DateTime { get; set; } = DateTime.Now;
    }
}
