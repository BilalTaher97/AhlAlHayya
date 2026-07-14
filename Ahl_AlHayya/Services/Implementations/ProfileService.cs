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

                // Validate email uniqueness
                if (await _profileRepository.EmailExistsAsync(model.Email, userId))
                    return (false, "البريد الإلكتروني مستخدم بالفعل بواسطة حساب آخر.");

                // Validate phone uniqueness
                if (await _profileRepository.PhoneExistsAsync(model.Phone, userId))
                    return (false, "رقم الهاتف مستخدم بالفعل بواسطة حساب آخر.");

                user.FullName = model.FullName;
                user.Email = model.Email;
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
    }
}
