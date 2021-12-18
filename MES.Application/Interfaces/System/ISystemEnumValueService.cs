using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Models;

namespace MES.Application.Interfaces.System
{
    public interface ISystemEnumValueService : IService<SystemEnumValue, SystemEnumValueViewModel, CreateSystemEnumValueCommand, EditSystemEnumValueCommand, DeleteSystemEnumValueCommand>
    {
    }
}
