using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Commands.System.SystemCompanySmsSetting
{
    public class DeleteSystemCompanySmsSettingCommand : SystemCompanySmsSettingCommand
    {
        public DeleteSystemCompanySmsSettingCommand()
        {

        }

        public DeleteSystemCompanySmsSettingCommand(long id)
        {
            Id = id;
        }
    }
}
