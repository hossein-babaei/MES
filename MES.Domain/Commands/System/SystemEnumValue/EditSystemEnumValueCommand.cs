namespace MES.Domain.Commands.System.SystemEnumValue
{
    public class EditSystemEnumValueCommand : SystemEnumValueCommand
    {
        public EditSystemEnumValueCommand()
        {

        }

        public EditSystemEnumValueCommand(long id, string enumValName, int enumValValue, long enumId)
        {
            Id = id;
            EnumValName = enumValName;
            EnumValValue = enumValValue;
            EnumId = enumId;
        }
    }
}
