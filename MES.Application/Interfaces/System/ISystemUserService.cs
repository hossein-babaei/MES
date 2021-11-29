using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemUserService : IService<ApplicationUser, SystemUserViewModel, CreateSystemUserCommand, EditSystemUserCommand, DeleteSystemUserCommand>
    {
    }
}
