using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemHelpService : IService<SystemHelp, SystemHelpViewModel, CreateSystemHelpCommand, EditSystemHelpCommand>
    {
        Task<List<SystemHelpViewModel>> Get(List<long> systemHelpIdList);
        Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs();
    }
}
