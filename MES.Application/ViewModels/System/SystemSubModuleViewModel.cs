using System;

namespace MES.Application.ViewModels.System
{
    public class SystemSubModuleViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string Note { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public long ModuleId { get; set; }
        public string RowId { get; set; }
    }
}
