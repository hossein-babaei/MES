using System.ComponentModel.DataAnnotations;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemModelPropertySearchModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }

        [EnumDataType(typeof(SystemModelPropertyRelationType))]
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;
        public bool SearchVisibility { get; set; } = false;

        [ForeignKey(nameof(SystemModel))]
        public long SystemModelId { get; set; }
        public SystemModelSearchModel SystemModel { get; set; }
    }
}
