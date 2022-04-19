namespace MES.Domain.Commands.System.SystemSecurityRolePermission
{
    public class EditSystemSecurityRolePermissionCommand : SystemSecurityRolePermissionCommand
    {
        public EditSystemSecurityRolePermissionCommand()
        {

        }

        public EditSystemSecurityRolePermissionCommand(long id, string roleId, long? moduleId, long? subModuleId, long? functionId, long? modelId, long? modelPropertyId, string treeId)
        {
            Id = id;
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
