using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels.System
{
    public class SystemSearchModelPropertySearchModel
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }

        [EnumDataType(typeof(SystemModelPropertyRelationType))]
        public SystemModelPropertyRelationType RelationType { get; set; }
        public bool AutoCompleteStatus { get; set; } = false;

        [ForeignKey(nameof(SystemSearchModel))]
        public long SystemSearchModelId { get; set; }
        public SystemSearchModelSearchModel SystemSearchModel { get; set; }
    }
}
