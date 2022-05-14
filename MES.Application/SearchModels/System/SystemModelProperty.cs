using System.ComponentModel.DataAnnotations;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using MES.Application.Library.Attributes;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/Settings/SystemModelProperties_Search", "")]
    public class SystemModelPropertySearchModel
    {
        public string Type { get; set; }

        [SelectedByDefaultForSearch]
        public string Name { get; set; }

        [EnumDataType(typeof(SystemModelPropertyRelationType))]
        public SystemModelPropertyRelationType RelationType { get; set; } = SystemModelPropertyRelationType.None;
    }
}
