using System.Collections.Generic;

namespace MES.Application.ViewModels.System
{
    public class SystemEnumViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string RowId { get; set; }
    }

    //another new instance in advanced search in repository
    public class EnumWithValueCollectionViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string RowId { get; set; }
        public List<SystemEnumValueViewModel> EnumValues { get; set; }
    }
}
