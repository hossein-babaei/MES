namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class CreateSystemSecurityUserPermissionCommand : SystemSecurityUserPermissionCommand
    {
        public CreateSystemSecurityUserPermissionCommand()
        {

        }

        public CreateSystemSecurityUserPermissionCommand(string userId, long? moduleId, long? subModuleId, long? functionId, long? modelId, long? modelPropertyId, string rolePermissionType)
        {
            UserId = userId;
            ModuleId = moduleId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
            ModelId = modelId;
            ModelPropertyId = modelPropertyId;
            RolePermissionType = rolePermissionType;
        }
    }
}
