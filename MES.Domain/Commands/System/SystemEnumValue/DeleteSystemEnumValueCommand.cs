namespace MES.Domain.Commands.System.SystemEnumValue
{
    public class DeleteSystemEnumValueCommand : SystemEnumValueCommand
    {
        public DeleteSystemEnumValueCommand()
        {

        }

        public DeleteSystemEnumValueCommand(long id, string enumValName, int enumValValue, long enumId)
        {
            Id = id;
            EnumValName = enumValName;
            EnumValValue = enumValValue;
            EnumId = enumId;
        }
    }
}
