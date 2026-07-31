using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileViewModel?> GetProfileAsync(int userId);
        Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(int userId, ProfileViewModel model);
        Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<(bool Success, bool DriverExists)> UpdateDriverDocumentsAsync(int userId, Microsoft.AspNetCore.Http.IFormFile? idCardFront, Microsoft.AspNetCore.Http.IFormFile? driverLicense, string uploadsFolder);
    }
}
