using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemEnumService : IService<SystemEnum, SystemEnumViewModel, CreateSystemEnumCommand, EditSystemEnumCommand, DeleteSystemEnumCommand>
    {
        public Task<List<EnumWithValueCollectionModel>> EnumWithValueCollection();
    }
}
