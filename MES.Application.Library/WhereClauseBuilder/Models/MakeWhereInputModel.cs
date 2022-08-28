using MES.Application.Library.Enums;

namespace MES.Application.Library.WhereClauseBuilder.Models
{
    public class MakeWhereInputModel
    {
        public string Glue { get; set; }
        public string ColumnType { get; set; }
        public string TableColumn { get; set; }
        public SystemModelPropertyRelationType ColumnRelationType { get; set; }
        public int Status { get; set; }
        public string Type { get; set; }
        public string Keyword { get; set; }
    }
}
