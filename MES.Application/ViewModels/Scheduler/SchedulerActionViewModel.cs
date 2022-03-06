using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.ViewModels.Scheduler
{
    public class SchedulerActionViewModel
    {
        public long Id { get; set; }
        public string BaseUrl { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemic { get; set; }
        public byte ActionType { get; set; }
        public string UserId { get; set; }
        public string RowId { get; set; }
    }
}
