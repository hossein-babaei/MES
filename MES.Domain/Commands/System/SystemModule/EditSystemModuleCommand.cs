using System;

namespace MES.Domain.Commands.System.SystemModule
{
    public class EditSystemModuleCommand : SystemModuleCommand
    {
        public EditSystemModuleCommand()
        {

        }

        public EditSystemModuleCommand(long id, string name, string shortName, string code, DateTime validForm, DateTime? validTo)
        {
            Id = id;
            Name = name;
            ShortName = shortName;
            Code = code;
            ValidFrom = validForm;
            ValidTo = validTo;
        }
    }
}
