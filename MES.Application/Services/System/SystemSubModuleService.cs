using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.System
{
    public class SystemSubModuleService : Service<SystemSubModule, SystemSubModuleViewModel, CreateSystemSubModuleCommand, EditSystemSubModuleCommand, DeleteSystemSubModuleCommand>, ISystemSubModuleService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemSubModuleRepository _repository;

        public SystemSubModuleService(ISystemSubModuleRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemSubModuleCommand(), new EditSystemSubModuleCommand(), new DeleteSystemSubModuleCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SystemSubModuleViewModel>> GetHasFunction()
        {
            return await _repository.Get().Include(a => a.SystemFunctions_SubModuleId).AsNoTracking().Where(a => a.SystemFunctions_SubModuleId.Any())
                .ProjectTo<SystemSubModuleViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Name).ToListAsync();
        }
    }
}
