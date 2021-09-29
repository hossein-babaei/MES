using MES.Application.Library.PresentationNotifier;
using MES.Domain.Core.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MES.Domain.Core.Bus
{
    public interface IMediatorHandler
    {
        Task<List<PresentationNotifierModel>> SendNotifierCommand<T>(T command) where T : PresentationNotifierCommand;
        Task<bool> SendCommand<T>(T command) where T : Command;
    }
}
