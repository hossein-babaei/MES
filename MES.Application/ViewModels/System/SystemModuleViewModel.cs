using System;

namespace MES.Application.ViewModels.System
{
    public class SystemModuleViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string RowId { get; set; }
    }
}
