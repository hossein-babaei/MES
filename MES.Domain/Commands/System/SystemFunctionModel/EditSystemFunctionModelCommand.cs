namespace MES.Domain.Commands.System.SystemFunctionModel
{
    public class EditSystemFunctionModelCommand : SystemFunctionModelCommand
    {
        public EditSystemFunctionModelCommand()
        {

        }

        public EditSystemFunctionModelCommand(long id, int sequence, int levelNumber, long systemModelId, long systemFunctionId)
        {
            Id = id;
            Sequence = sequence;
            LevelNumber = levelNumber;
            SystemModelId = systemModelId;
            SystemFunctionId = systemFunctionId;
        }
    }
}
