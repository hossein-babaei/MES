using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;

namespace MES.Application.Services.System
{
    public class SystemRoleService : Service<ApplicationRole, SystemRoleViewModel, CreateSystemRoleCommand, EditSystemRoleCommand, DeleteSystemRoleCommand>, ISystemRoleService
    {
        public SystemRoleService(ISystemRoleRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemRoleCommand(), new EditSystemRoleCommand(), new DeleteSystemRoleCommand())
        {
        }
    }
}
