using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemSecurityRolePermission;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemSecurityRolePermissionService : Service<SystemSecurityRolePermission, SystemSecurityRolePermissionViewModel, CreateSystemSecurityRolePermissionCommand, EditSystemSecurityRolePermissionCommand, DeleteSystemSecurityRolePermissionCommand>, ISystemSecurityRolePermissionService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemSecurityRolePermissionRepository _repository;

        public SystemSecurityRolePermissionService(ISystemSecurityRolePermissionRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemSecurityRolePermissionCommand(), new EditSystemSecurityRolePermissionCommand(), new DeleteSystemSecurityRolePermissionCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<bool> Any(string roleId)
        {
            return await _repository.Get().AnyAsync(a => a.RoleId.Equals(roleId));
        }

        public async Task<List<SecurityRolePermissionTreeViewModel>> GetRolePermissionsForBuildSecurityTree(string roleId)
        {
            var data = await _repository.Get().Include(a => a.Types_RolePermissionId).Include(a => a.SystemModule).Include(a => a.SystemSubModule).Include(a => a.SystemFunction).Include(a => a.SystemModel).Include(a => a.SystemModelProperty)
                .Where(a => a.RoleId.Equals(roleId))
                .Select(a => new SecurityRolePermissionTreeViewModel
                {
                    Id = a.Id,
                    Type = a.ModuleId.HasValue ? PermissionVMRelationType.Module : a.SubModuleId.HasValue ? PermissionVMRelationType.Submodule : a.FunctionId.HasValue ? PermissionVMRelationType.Function : a.ModelId.HasValue ? PermissionVMRelationType.Model : PermissionVMRelationType.ModelProperty,
                    ItemId = a.ModuleId.HasValue ? a.ModuleId.Value : a.SubModuleId.HasValue ? a.SubModuleId.Value : a.FunctionId.HasValue ? a.FunctionId.Value : a.ModelId.HasValue ? a.ModelId.Value : a.ModelPropertyId.Value,
                    ParentId = a.ParentId,
                    PermissionTypes = a.Types_RolePermissionId.Select(a => a.Type).ToList(),
                    //expanded = !a.Types_RolePermissionId.Any(a => a.Type.Equals(SystemPermissionTypes.Deny)),
                    Title = a.ModuleId.HasValue ? a.SystemModule.Name : a.SubModuleId.HasValue ? a.SystemSubModule.Name : a.FunctionId.HasValue ? a.SystemFunction.Name : a.ModelId.HasValue ? a.SystemModel.Name : a.SystemModelProperty.Name,
                    LevelNo = a.ModuleId.HasValue ? 0 : a.SubModuleId.HasValue ? 1 : a.FunctionId.HasValue ? 2 : a.ModelId.HasValue ? 3 : 4,
                    HasChild = _repository.Get().AsNoTracking().Any(o => o.ParentId == a.Id) ? true : false,
                    ChildCount = 0,
                    TreeId = a.TreeId,
                    IsChanged = false,
                    IsVisible = a.ModuleId.HasValue
                }).AsNoTracking().ToListAsync();

            foreach (var item in data)
            {
                if (item.HasChild)
                    item.ChildCount = TreeIdExtension.GetNodeNextLevelChildCount(data, item.Id, item.LevelNo);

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
    }
}
