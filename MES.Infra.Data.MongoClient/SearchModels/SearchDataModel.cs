using MES.Application.Library.Enums;

namespace MES.Infra.Data.MongoClient.SearchModels
{
    public class SearchDataModel
    {
        public string Glue { get; set; }
        public string ConditionType { get; set; }
        public string ColumnType { get; set; }
        public SystemModelPropertyRelationType ColumnRelationType { get; set; }
        public string Column { get; set; }
        public byte Status { get; set; }
        public string Type { get; set; }
        public string Keyword { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
    }
}
