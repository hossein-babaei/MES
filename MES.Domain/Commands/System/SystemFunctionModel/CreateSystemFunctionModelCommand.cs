namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class CreateSystemFunctionModelCommand : SystemFunctionModelCommand
    {
        public CreateSystemFunctionModelCommand()
        {

        }

        public CreateSystemFunctionModelCommand(int sequence, int levelNumber, long systemModelId, long systemFunctionId)
        {
            Sequence = sequence;
            LevelNumber = levelNumber;
            SystemModelId = systemModelId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
