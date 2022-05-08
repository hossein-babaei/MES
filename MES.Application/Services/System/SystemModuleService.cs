using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.System
{
    public class SystemModuleService : Service<SystemModule, SystemModuleViewModel, CreateSystemModuleCommand, EditSystemModuleCommand, DeleteSystemModuleCommand>, ISystemModuleService
    {
        public SystemModuleService(ISystemModuleRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemModuleCommand(), new EditSystemModuleCommand(), new DeleteSystemModuleCommand())
        {
        }
    }
}
