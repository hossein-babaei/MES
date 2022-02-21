using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapService : IService<SystemNavigationMap, SystemNavigationMapViewModel, CreateSystemNavigationMapCommand, EditSystemNavigationMapCommand, DeleteSystemNavigationMapCommand>
    {
        Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit);
    }
}
