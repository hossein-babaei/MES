using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemFunction
{
    public class SystemFunctionCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string CreatorId { get; set; }
        public long SubModuleId { get; set; }
        public long? SystemModelId { get; set; }
    }
}
