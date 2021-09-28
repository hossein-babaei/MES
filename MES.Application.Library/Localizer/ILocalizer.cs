using System.Threading.Tasks;

namespace MES.Application.Library.Localizer
{
    public interface ILocalizer
    {
        Task<string> Translate(string key);
    }
}
