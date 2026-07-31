using Ahl_AlHayya.Models;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IFineService
    {
        Task<FinesViewModel> GetUserFinesPageAsync(int userId);
    }
}
