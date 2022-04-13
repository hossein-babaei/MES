namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class EditSystemSecurityUserPermissionCommand : SystemSecurityUserPermissionCommand
    {
        public EditSystemSecurityUserPermissionCommand()
        {

        }

        public EditSystemSecurityUserPermissionCommand(long id, string userId, long? moduleId, long? subModuleId, long? functionId, long? modelId, long? modelPropertyId, string rolePermissionType)
        {
            Id = id;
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
