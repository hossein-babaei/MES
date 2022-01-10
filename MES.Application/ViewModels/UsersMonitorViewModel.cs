using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels
{
    public class UsersMonitorViewModel
    {
        public string ActivityId { get; set; }

        [Display(Name = "UsersMonitorViewModel**SessionId")]
        public string SessionId { get; set; }

        [Display(Name = "UsersMonitorViewModel**Fullname")]
        public string Fullname { get; set; }

        [Display(Name = "UsersMonitorViewModel**Avatar")]
        public string Avatar { get; set; }
        public string UserId { get; set; }

        [Display(Name = "UsersMonitorViewModel**IpAddress")]
        public string IpAddress { get; set; }

        [Display(Name = "UsersMonitorViewModel**DeviceName")]
        public string DeviceName { get; set; }

        [Display(Name = "UsersMonitorViewModel**Path")]
        public string LastActivityPath { get; set; }

        [Display(Name = "UsersMonitorViewModel**FunctionName")]
        public string FunctionName { get; set; }

        [Display(Name = "UsersMonitorViewModel**Time")]
        public DateTime DateTime { get; set; }

        public List<string> TrackingIdList { get; set; }
    }
}
