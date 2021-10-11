using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemLanguageService : IService<SystemLanguage, SystemLanguageViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>
    {
    }
}
