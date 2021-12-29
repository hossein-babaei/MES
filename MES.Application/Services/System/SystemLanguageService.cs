using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemLanguageService : Service<SystemLanguage, SystemLanguageViewModel, CreateSystemLanguageCommand, EditSystemLanguageCommand, DeleteSystemLanguageCommand>, ISystemLanguageService
    {
        private readonly ISystemLanguageRepository _repository;

        public SystemLanguageService(ISystemLanguageRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemLanguageCommand(), new EditSystemLanguageCommand(), new DeleteSystemLanguageCommand())
        {
            _repository = repository;
        }

        public async Task<long?> GetLanguageIdByCultureName(string cultureName)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Name.Equals(cultureName)).Select(a => a.Id).FirstOrDefaultAsync();
        }
    }
}
