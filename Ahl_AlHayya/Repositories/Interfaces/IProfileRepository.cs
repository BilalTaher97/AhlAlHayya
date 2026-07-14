using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IProfileRepository
    {
        Task<User?> GetUserByIdAsync(int userId);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> EmailExistsAsync(string email, int excludeUserId);
        Task<bool> PhoneExistsAsync(string phone, int excludeUserId);
    }
}
