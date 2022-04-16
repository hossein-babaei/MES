using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermission.Custom;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermission.Custom
{
    public class CreateSecurityUserPermissionDefaultsForUserHandler : IRequestHandler<CreateSecurityUserPermissionDefaultsForUserCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModuleRepository _moduleRepository;
        private readonly ISystemSecurityUserPermissionRepository _repository;

        public CreateSecurityUserPermissionDefaultsForUserHandler(IPresentationNotifier notifier, ISystemModuleRepository moduleRepository, ISystemSecurityUserPermissionRepository repository)
        {
            _notifier = notifier;
            _moduleRepository = moduleRepository;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSecurityUserPermissionDefaultsForUserCommand request, CancellationToken cancellationToken)
        {
            
            var data = await _moduleRepository.GetGetModuleWithSubAndFunctions();

            List<Models.SystemSecurityUserPermission> moduleList = new();
            foreach (var moduleId in data.ModuleIds)
            {
                var userPermission = new Models.SystemSecurityUserPermission
                {
                    ModuleId = moduleId,
                    UserId = request.UserId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    TreeId = "/"
                };

                userPermission.Types_UserPermissionId = new List<Models.SystemSecurityUserPermissionType>
                {
                    new Models.SystemSecurityUserPermissionType
                    {
                        SystemSecurityUserPermission = userPermission,
                        Type = SystemPermissionTypes.NotSet
                    }
                };
                moduleList.Add(userPermission);
            }

            foreach (var sub in data.SubModules)
            {
                var module = moduleList.Single(a => a.ModuleId.HasValue && a.ModuleId.Equals(sub.ModuleId));
                var userPermission = new Models.SystemSecurityUserPermission
                {
                    Parent = module,
                    SubModuleId = sub.Id,
                    UserId = request.UserId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    TreeId = "/"
                };

                userPermission.Types_UserPermissionId = new List<Models.SystemSecurityUserPermissionType>
                {
                    new Models.SystemSecurityUserPermissionType
                    {
                        SystemSecurityUserPermission = userPermission,
                        Type = SystemPermissionTypes.NotSet
                    }
                };
                moduleList.Add(userPermission);
            }

            foreach (var func in data.Functions)
            {
                var subModule = moduleList.Single(a => a.SubModuleId.HasValue && a.SubModuleId.Equals(func.SubModuleId));

                var userPermission = new Models.SystemSecurityUserPermission
                {
                    Parent = subModule,
                    FunctionId = func.Id,
                    UserId = request.UserId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    TreeId = "/"
                };

                userPermission.Types_UserPermissionId = new List<Models.SystemSecurityUserPermissionType>
                {
                    new Models.SystemSecurityUserPermissionType
                    {
                        SystemSecurityUserPermission = userPermission,
                        Type = SystemPermissionTypes.NotSet
                    }
                };
                moduleList.Add(userPermission);
            }

            foreach (var model in data.Models)
            {
                var function = moduleList.Single(a => a.FunctionId.HasValue && a.FunctionId.Equals(model.FunctionId));

                var userPermission = new Models.SystemSecurityUserPermission
                {
                    Parent = function,
                    ModelId = model.Id,
                    UserId = request.UserId,
                    RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                    TreeId = "/"
                };

                userPermission.Types_UserPermissionId = new List<Models.SystemSecurityUserPermissionType>
                {
                    new Models.SystemSecurityUserPermissionType
                    {
                        SystemSecurityUserPermission = userPermission,
                        Type = SystemPermissionTypes.NotSet
                    }
                };
                moduleList.Add(userPermission);
            }

            foreach (var modelProperty in data.ModelProperties)
            {
                var models = moduleList.Where(a => a.ModelId.HasValue && a.ModelId.Equals(modelProperty.ModelId)).ToList();

                foreach (var model in models)
                {
                    var userPermission = new Models.SystemSecurityUserPermission
                    {
                        Parent = model,
                        ModelPropertyId = modelProperty.Id,
                        UserId = request.UserId,
                        RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                        TreeId = "/"
                    };

                    userPermission.Types_UserPermissionId = new List<Models.SystemSecurityUserPermissionType>
                {
                    new Models.SystemSecurityUserPermissionType
                    {
                        SystemSecurityUserPermission = userPermission,
                        Type = SystemPermissionTypes.NotSet
                    }
                };
                    moduleList.Add(userPermission);
                }
            }
            _repository.AddRange(moduleList.AsEnumerable());

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
