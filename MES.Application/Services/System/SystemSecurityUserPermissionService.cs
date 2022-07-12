using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Domain.Commands.System.SystemSecurityUserPermission.Custom;
using MES.Application.Library.PresentationNotifier;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.Extensions;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemSecurityUserPermissionService : Service<SystemSecurityUserPermission, SystemSecurityUserPermissionViewModel, CreateSystemSecurityUserPermissionCommand, EditSystemSecurityUserPermissionCommand, DeleteSystemSecurityUserPermissionCommand>, ISystemSecurityUserPermissionService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly ISystemSecurityUserPermissionRepository _repository;
        private readonly ISystemRouteRepository _systemRouteRepository;

        public SystemSecurityUserPermissionService(ISystemSecurityUserPermissionRepository repository, IMediatorHandler bus, IMapper autoMapper,  ISystemRouteRepository systemRouteRepository, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemSecurityUserPermissionCommand(), new EditSystemSecurityUserPermissionCommand(), new DeleteSystemSecurityUserPermissionCommand())
        {
            _autoMapper = autoMapper;
            _bus = bus;
            _repository = repository;
            _systemRouteRepository = systemRouteRepository;
        }

        public async Task<List<PresentationNotifierModel>> CreateSecurityUserPermissionDefaultsForUser(string userId)
        {
            return await _bus.SendCommand(new CreateSecurityUserPermissionDefaultsForUserCommand { UserId = userId });
        }

        public async Task<List<SystemSecurityUserPermissionTreeViewModel>> GetTreeByUserId(string userId)
        {
            var data = await _repository.Get().Include(a => a.Types_UserPermissionId).Include(a => a.SystemModule).Include(a => a.SystemSubModule).Include(a => a.SystemFunction).Include(a => a.SystemModel).Include(a => a.SystemModelProperty)
                .Where(a => a.UserId.Equals(userId))
                .Select(a => new SystemSecurityUserPermissionTreeViewModel
                {
                    Id = a.Id,
                    Type = a.ModuleId.HasValue ? PermissionVMRelationType.Module : a.SubModuleId.HasValue ? PermissionVMRelationType.Submodule : a.FunctionId.HasValue ? PermissionVMRelationType.Function : a.ModelId.HasValue ? PermissionVMRelationType.Model : PermissionVMRelationType.ModelProperty,
                    ItemId = a.ModuleId.HasValue ? a.ModuleId.Value : a.SubModuleId.HasValue ? a.SubModuleId.Value : a.FunctionId.HasValue ? a.FunctionId.Value : a.ModelId.HasValue ? a.ModelId.Value : a.ModelPropertyId.Value,
                    ParentId = a.ParentId,
                    PermissionTypes = a.Types_UserPermissionId.Select(a => a.Type).ToList(),
                    IsExpanded = false,
                    IsVisible = a.ModuleId.HasValue,
                    RolePermissionType = new List<SystemPermissionTypes>(),
                    RolePermissionTypeString = a.RolePermissionType,
                    UserId = a.UserId,
                    Title = a.ModuleId.HasValue ? a.SystemModule.Name : a.SubModuleId.HasValue ? a.SystemSubModule.Name : a.FunctionId.HasValue ? a.SystemFunction.Name : a.ModelId.HasValue ? a.SystemModel.Name : a.SystemModelProperty.Name,
                    LevelNo = a.ModuleId.HasValue ? 0 : a.SubModuleId.HasValue ? 1 : a.FunctionId.HasValue ? 2 : a.ModelId.HasValue ? 3 : 4,
                    HasChild = _repository.Get().AsNoTracking().Any(o => o.ParentId == a.Id) ? true : false,
                    ChildCount = 0,
                    TreeId = a.TreeId,
                    IsChanged = false
                }).AsNoTracking().ToListAsync();

            var routes = await _systemRouteRepository.Get().AsNoTracking().Where(a => a.FunctionId.HasValue && !string.IsNullOrWhiteSpace(a.ModelName))
                .Select(a => new { a.FunctionId, a.ModelName, a.DisplayName, a.Type }).ToListAsync();

            foreach (var item in data)
            {
                if (item.HasChild)
                    item.ChildCount = TreeIdExtension.GetNodeNextLevelChildCount(data, item.Id, item.LevelNo);

                if (item.Type == PermissionVMRelationType.Model)
                {
                    long? functionId = data.Where(a => a.Id.Equals(item.ParentId)).Select(a => a.ItemId).Single();
                    var routeList = routes.Where(a => a.FunctionId.Equals(functionId) && a.ModelName.Equals(item.Title)).ToList();

                    if (routeList.Any())
                    {
                        if (routeList.Count == 1)
                            item.Subtitle = routeList.First().DisplayName;
                        else
                        {
                            if (routeList.Any(a => a.Type == SystemRouteTypes.Read))
                                item.Subtitle = routeList.Single(a => a.Type == SystemRouteTypes.Read).DisplayName;
                            else if (routeList.Any(a => a.Type == SystemRouteTypes.PostUpdate))
                                item.Subtitle = routeList.Single(a => a.Type == SystemRouteTypes.PostUpdate).DisplayName;
                            else if (routeList.Any(a => a.Type == SystemRouteTypes.Create))
                                item.Subtitle = routeList.Single(a => a.Type == SystemRouteTypes.Create).DisplayName;
                            else
                                item.Subtitle = routeList.OrderBy(a => a.Type).First().DisplayName;
                        }
                    }
                }

                foreach (var rolePerm in item.RolePermissionTypeString.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList())
                    item.RolePermissionType.Add((SystemPermissionTypes)rolePerm);

                item.RolePermissionTypeString = "";

                if (!item.PermissionTypes.Contains(SystemPermissionTypes.NotSet))
                {
                    item.IsVisible = true;
                    if (item.LevelNo != 0)
                    {
                        var parents = data.Where(a => item.TreeId.Split('/', StringSplitOptions.None).Contains(a.Id.ToString()) && a.Id != item.Id).ToList();
                        foreach (var parent in parents)
                        {
                            parent.IsExpanded = true;
                            parent.IsVisible = true;
                        }
                    }
                }
            }
            return data;
        }

        public async Task<List<SystemSecurityUserPermissionForBuildSecurityTreeViewModel>> GetUserPermissionsForBuildSecurityTree(string userId)
        {
            return await _repository.Get().Include(a => a.Types_UserPermissionId).AsNoTracking().Where(a => a.UserId.Equals(userId) && (a.FunctionId.HasValue || a.ModelId.HasValue || a.ModelPropertyId.HasValue))
                 .ProjectTo<SystemSecurityUserPermissionForBuildSecurityTreeViewModel>(_autoMapper.ConfigurationProvider)
                 .OrderByDescending(a => a.FunctionId.HasValue).ThenByDescending(a => a.ModelId.HasValue).ThenByDescending(a => a.ModelPropertyId.HasValue).ToListAsync();
        }

        public async Task<bool> IsUserHasPermission(string userId)
        {
            return await _repository.Get().AsNoTracking().AnyAsync(a => a.UserId.Equals(userId));
        }
    }
}
