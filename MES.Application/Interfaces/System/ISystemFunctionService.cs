using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemFunctionService : IService<SystemFunction, SystemFunctionViewModel, CreateSystemFunctionCommand, EditSystemFunctionCommand, DeleteSystemFunctionCommand>
    {
    }
}
