namespace MES.Domain.Commands.System.SystemColumn
{
    public class CreateSystemColumnCommand : SystemColumnCommand
    {
        public CreateSystemColumnCommand()
        {

        }

        public CreateSystemColumnCommand(string name, byte type, bool isDbRequired, int length, long systemFunctionId)
        {
            Id = 0;
            Name = name;
            Type = type;
            IsDbRequired = isDbRequired;
            Length = length;
            SystemFunctionId = systemFunctionId;
        }
    }
}
