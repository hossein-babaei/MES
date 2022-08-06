using System.Collections.Generic;

namespace MES.Application.ViewModels.System
{
    public class SystemFunctionModelViewModel
    {
        public long Id { get; set; }
        public int Sequence { get; set; }
        public int LevelNumber { get; set; }
        public long SystemFunctionId { get; set; }
        public long SystemModelId { get; set; }
    }

    public class SystemFunctionModelWithModelViewModel
    {
        public long FunctionId { get; set; }
        public long ModelId { get; set; }
        public string ModelName { get; set; }
        public List<SystemModelPropertyViewModel> Properties { get; set; }
    }

    public class SystemFunctionModelWithNavigationPropertiesViewModel
    {
        public long Id { get; set; }

        public long SystemModelId { get; set; }
        public SystemModelWithNavigationPropertiesViewModel SystemModel { get; set; }

        public long SystemFunctionId { get; set; }
        public SystemFunctionWithNavigationPropertiesViewModel SystemFunction { get; set; }
    }
}
