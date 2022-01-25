using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Infra.Data.MongoClient.Models
{
    public class SystemFunction
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string CreatorId { get; set; }
        public long SubModuleId { get; set; }
        public long? SystemModelId { get; set; }
        public string RowId { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
