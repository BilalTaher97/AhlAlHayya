using Ahl_AlHayya.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IFineRepository
    {
        Task<List<Fine>> GetUserFinesAsync(int userId);
        Task<decimal> GetTotalUnpaidFinesAsync(int userId);
    }
}
