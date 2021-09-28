using MES.Application.ViewModels.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemHelpService
    {
        Task<IEnumerable<SystemHelpViewModel>> GetSystemHelps();
        Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs();
    }
}
