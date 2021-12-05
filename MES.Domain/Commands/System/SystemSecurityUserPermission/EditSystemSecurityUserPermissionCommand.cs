namespace MES.Domain.Commands.System.SystemSecurityUserPermission
{
    public class EditSystemSecurityUserPermissionCommand : SystemSecurityUserPermissionCommand
    {
        public EditSystemSecurityUserPermissionCommand()
        {

        }

        public EditSystemSecurityUserPermissionCommand(long id, string userId, long? moduleId, long? subModuleId, long? functionId, string rolePermissionType)
        {
            Id = id;
            UserId = userId;
            ModuleId = moduleId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
            RolePermissionType = rolePermissionType;
        }
    }
}
