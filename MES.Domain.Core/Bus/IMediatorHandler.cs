using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Core.Commands;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.Core.Bus
{
    public interface IMediatorHandler
    {
        Task<List<PresentationNotifierModel>> SendCommand<T>(T command, CancellationToken cancellationToken = default) where T : Command;
        Task<SaveChatMessageOutputModel> SendSaveChatChatMessageCommand<T>(T command, CancellationToken cancellationToken = default) where T : SaveChatMessageCommand;
    }
}
