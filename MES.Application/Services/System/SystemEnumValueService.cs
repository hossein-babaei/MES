using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.System
{
    public class SystemEnumValueService : Service<SystemEnumValue, SystemEnumValueViewModel, CreateSystemEnumValueCommand, EditSystemEnumValueCommand, DeleteSystemEnumValueCommand>, ISystemEnumValueService
    {
        public SystemEnumValueService(ISystemEnumValueRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemEnumValueCommand(), new EditSystemEnumValueCommand(), new DeleteSystemEnumValueCommand())
        {
        }
    }
}
