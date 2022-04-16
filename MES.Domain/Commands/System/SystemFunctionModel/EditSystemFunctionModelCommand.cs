namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class EditSystemFunctionModelCommand : SystemFunctionModelCommand
    {
        public EditSystemFunctionModelCommand()
        {

        }

        public EditSystemFunctionModelCommand(long id, long systemModelId, long systemFunctionId)
        {
            Id = id;
            SystemModelId = systemModelId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
