namespace MES.Domain.Commands.System.SystemEnumValue
{
    public class CreateSystemEnumValueCommand : SystemEnumValueCommand
    {
        public CreateSystemEnumValueCommand()
        {

        }

        public CreateSystemEnumValueCommand(string enumValName, int enumValValue, long enumId)
        {
            Id = 0;
            EnumValName = enumValName;
            EnumValValue = enumValValue;
            EnumId = enumId;
        }
    }
}
