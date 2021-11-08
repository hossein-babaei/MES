using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemMailService : IService<SystemMail, SystemMailViewModel, CreateSystemMailCommand, EditSystemMailCommand, DeleteSystemMailCommand>
    {
    }
}
