using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;

namespace Ahl_AlHayya.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(IProfileRepository profileRepository, ILogger<ProfileService> logger)
        {
            _profileRepository = profileRepository;
            _logger = logger;
        }

        public async Task<ProfileViewModel?> GetProfileAsync(int userId)
        {
            var user = await _profileRepository.GetUserByIdAsync(userId);
            if (user == null) return null;

            return new ProfileViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber,
                ProfileImage = user.ProfileImage
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateProfileAsync(int userId, ProfileViewModel model)
        {
            try
            {
                var user = await _profileRepository.GetUserByIdAsync(userId);
                if (user == null) return (false, "المستخدم غير موجود.");

                if (await _profileRepository.EmailExistsAsync(model.Email, userId))
                    return (false, "البريد الإلكتروني مستخدم بالفعل بواسطة حساب آخر.");

                if (await _profileRepository.PhoneExistsAsync(model.Phone, userId))
                    return (false, "رقم الهاتف مستخدم بالفعل بواسطة حساب آخر.");

                user.FullName    = model.FullName;
                user.Email       = model.Email;
                user.PhoneNumber = model.Phone;

                bool updated = await _profileRepository.UpdateUserAsync(user);
                return (updated, updated ? null : "لم يتم تغيير أي بيانات.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user ID {UserId}", userId);
                return (false, "حدث خطأ غير متوقع أثناء حفظ التغييرات.");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _profileRepository.GetUserByIdAsync(userId);
                if (user == null) return (false, "المستخدم غير موجود.");

                // Verify the current password
                if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                    return (false, "كلمة المرور الحالية غير صحيحة.");

                // Hash and save the new password
                string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 11);
                bool saved = await _profileRepository.ChangePasswordAsync(userId, newHash);
                return (saved, saved ? null : "حدث خطأ أثناء حفظ كلمة المرور الجديدة.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user ID {UserId}", userId);
                return (false, "حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
            }
        }
        public async Task<(bool Success, bool DriverExists)> UpdateDriverDocumentsAsync(int userId, Microsoft.AspNetCore.Http.IFormFile? idCardFront, Microsoft.AspNetCore.Http.IFormFile? driverLicense, string uploadsFolder)
        {
            try
            {
                var driver = await _profileRepository.GetDriverByUserIdAsync(userId);
                if (driver == null) return (false, false);

                bool updated = false;

                if (idCardFront != null && idCardFront.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(idCardFront.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await idCardFront.CopyToAsync(fileStream);
                    }
                    driver.IdCardImage = "/uploads/documents/" + uniqueFileName;
                    updated = true;
                }

                if (driverLicense != null && driverLicense.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(driverLicense.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await driverLicense.CopyToAsync(fileStream);
                    }
                    driver.DriverLicenseImage = "/uploads/documents/" + uniqueFileName;
                    updated = true;
                }

                if (updated)
                {
                    bool saved = await _profileRepository.UpdateDriverAsync(driver);
                    return (saved, true);
                }

                return (false, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating driver documents for user ID {UserId}", userId);
                return (false, true);
            }
        }
    }
}
