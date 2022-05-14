using MES.Application.Library.Attributes;
using System;

namespace MES.Application.SearchModels
{
    [SearchModelPath("/Function/Function_Search", "")]
    public class SystemFunctionSearchModel
    {
        public long Id { get; set; }

        [SelectedByDefaultForSearch]
        public string Name { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; }
        public DateTime? HelpLastEdit { get; set; }
    }
}
