using System;
using System.Collections.Generic;

namespace MES.Domain.DirectCommands.System.SystemModule
{
    public class GetModuleWithSubAndFunction
    {
        public List<long> ModuleIds { get; set; }
        public List<(long Id, long ModuleId)> SubModules { get; set; }
        public List<(long Id, long SubModuleId)> Functions { get; set; }
        public List<(long Id, long FunctionId)> Models { get; set; }
        public List<(long Id, long ModelId)> ModelProperties { get; set; }
    }
}
