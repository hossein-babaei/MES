namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class CreateSystemFunctionModelCommand : SystemFunctionModelCommand
    {
        public CreateSystemFunctionModelCommand()
        {

        }

        public CreateSystemFunctionModelCommand(long systemModelId, long systemFunctionId)
        {
            SystemModelId = systemModelId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
