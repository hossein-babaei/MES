using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels
{
    public class UsersMonitorViewModel
    {
        public string Id { get; set; }

        [Display(Name = "UsersMonitorViewModel**Fullname")]
        public string Fullname { get; set; }

        [Display(Name = "UsersMonitorViewModel**Avatar")]
        public string Avatar { get; set; }
        public string UserId { get; set; }

        [Display(Name = "UsersMonitorViewModel**IpAddress")]
        public string IpAddress { get; set; }

        [Display(Name = "UsersMonitorViewModel**DeviceName")]
        public string DeviceName { get; set; }

        [Display(Name = "UsersMonitorViewModel**Controller")]
        public string Controller { get; set; }

        [Display(Name = "UsersMonitorViewModel**Action")]
        public string Action { get; set; }

        [Display(Name = "UsersMonitorViewModel**Time")]
        public DateTime DateTime { get; set; }
    }
}
