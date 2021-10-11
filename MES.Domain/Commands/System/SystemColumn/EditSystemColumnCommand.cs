namespace MES.Domain.Commands.System.SystemColumn
{
    public class EditSystemColumnCommand : SystemColumnCommand
    {
        public EditSystemColumnCommand()
        {

        }

        public EditSystemColumnCommand(long id, string name, byte type, bool isDbRequired, int length, long systemFunctionId)
        {
            Id = id;
            Name = name;
            Type = type;
            IsDbRequired = isDbRequired;
            Length = length;
            SystemFunctionId = systemFunctionId;
        }
    }
}
