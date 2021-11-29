using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemRoleService : IService<ApplicationRole, SystemRoleViewModel, CreateSystemRoleCommand, EditSystemRoleCommand, DeleteSystemRoleCommand>
    {
    }
}
