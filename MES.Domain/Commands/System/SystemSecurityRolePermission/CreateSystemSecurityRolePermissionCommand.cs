namespace MES.Domain.Commands.System.SystemSecurityRolePermission
{
    public class CreateSystemSecurityRolePermissionCommand : SystemSecurityRolePermissionCommand
    {
        public CreateSystemSecurityRolePermissionCommand()
        {

        }

        public CreateSystemSecurityRolePermissionCommand(string roleId, long? moduleId, long? subModuleId, long? functionId, long? modelId, long? modelPropertyId, string treeId)
        {
            RoleId = roleId;
            ModuleId = moduleId;
            SubModuleId = subModuleId;
            FunctionId = functionId;
            ModelId = modelId;
            ModelPropertyId = modelPropertyId;
            TreeId = treeId;
        }
    }
}
