using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemHelpService : IService<SystemHelp, SystemHelpViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand>
    {
        Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs();
    }
}
