using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemLanguageService : Service<SystemLanguage, SystemLanguageViewModel, CreateSystemLanguageCommand, EditSystemLanguageCommand, DeleteSystemLanguageCommand>, ISystemLanguageService
    {
        public SystemLanguageService(ISystemLanguageRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemLanguageCommand(), new EditSystemLanguageCommand(), new DeleteSystemLanguageCommand())
        {
        }
    }
}
