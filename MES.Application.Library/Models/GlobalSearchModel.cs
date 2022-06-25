using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.Library.Models
{
    public class ContainerNodeModel
    {
        public string Glue { get; set; }
        public List<ItemsModel> Items { get; set; }
        public List<ContainerNodeModel> Containers { get; set; }
    }

    public class ItemsModel
    {
        public string Column { get; set; }
        public string Status { get; set; }
        public SystemModelPropertyRelationType RelationType { get; set; }
        public string Operator { get; set; }
        public string Keyword { get; set; }
        public string ConditionType { get; set; }
        public string ColumnType { get; set; }
    }
}
