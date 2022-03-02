using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRecipientService
    {
        public Task<int> GetUnreadMessageCount(string userId);
    }
}
