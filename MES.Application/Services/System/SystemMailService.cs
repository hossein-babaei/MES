using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.System
{
    public class SystemMailService : Service<SystemMail, SystemMailViewModel, CreateSystemMailCommand, EditSystemMailCommand, DeleteSystemMailCommand>, ISystemMailService
    {
        public SystemMailService(ISystemMailRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemMailCommand(), new EditSystemMailCommand(), new DeleteSystemMailCommand())
        {
        }
    }
}
