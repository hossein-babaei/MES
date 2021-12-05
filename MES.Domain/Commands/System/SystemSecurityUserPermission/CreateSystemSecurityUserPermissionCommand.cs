namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class CreateSystemSecurityUserPermissionCommand : SystemSecurityUserPermissionCommand
    {
        public CreateSystemSecurityUserPermissionCommand()
        {

        }

        public CreateSystemSecurityUserPermissionCommand(string userId, long? moduleId, long? subModuleId, long? functionId, string rolePermissionType)
        {
            UserId = userId;
            ModuleId = moduleId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
            RolePermissionType = rolePermissionType;
        }
    }
}
