using System.Threading.Tasks;

namespace TalentoPlus.Web.Services.Interfaces
{
    public interface IAiService
    {
        Task<string> ProcessQueryAsync(string question);
    }
}
