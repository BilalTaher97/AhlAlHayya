using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileViewModel?> GetProfileAsync(int userId);
        Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(int userId, ProfileViewModel model);
    }
}
