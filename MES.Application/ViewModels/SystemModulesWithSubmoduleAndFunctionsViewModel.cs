using MES.Application.ViewModels.System;
using System.Collections.Generic;

namespace MES.Application.ViewModels
{
    public class SystemModulesWithSubmoduleAndFunctionsViewModel
    {
        public List<SystemModuleViewModel> Modules { get; set; }
        public List<SystemSubModuleViewModel> SubModules { get; set; }
        public List<SystemFunctionViewModel> Functions { get; set; }
    }
}
