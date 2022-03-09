using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapService : IService<SystemNavigationMap, SystemNavigationMapViewModel, CreateSystemNavigationMapCommand, EditSystemNavigationMapCommand, DeleteSystemNavigationMapCommand>
    {
        public Task<bool> AnyChildren(long parentId);
        public Task<List<PresentationNotifierModel>> CreateNavigationMap(CreateNavigationMapViewModel input, string culture, bool isChild);
        public Task<List<SystemNavigationMapViewModel>> GetListByTypeId(long typeId, int nodeLevelLimit);
        public Task<int> MaxChildSequence(long parentId);
    }
}
