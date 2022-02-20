using System;

namespace MES.Application.ViewModels.System
{
    public class SystemFunctionViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; } = 0;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string CreatorId { get; set; }
        public long SubModuleId { get; set; }
        public long? SystemModelId { get; set; }
        public string RowId { get; set; }
    }
}
