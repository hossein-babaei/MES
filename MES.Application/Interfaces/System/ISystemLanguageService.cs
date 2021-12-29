using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemLanguageService : IService<SystemLanguage, SystemLanguageViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>
    {
        public Task<long?> GetLanguageIdByCultureName(string cultureName);
    }
}
