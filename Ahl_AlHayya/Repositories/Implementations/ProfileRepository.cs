using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ahl_AlHayya.Repositories.Implementations
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _context;

        public ProfileRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EmailExistsAsync(string email, int excludeUserId)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email && u.UserId != excludeUserId);
        }

        public async Task<bool> PhoneExistsAsync(string phone, int excludeUserId)
        {
            return await _context.Users
                .AnyAsync(u => u.PhoneNumber == phone && u.UserId != excludeUserId);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string newPasswordHash)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.PasswordHash = newPasswordHash;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Driver?> GetDriverByUserIdAsync(int userId)
        {
            return await _context.Drivers
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<bool> UpdateDriverAsync(Driver driver)
        {
            _context.Drivers.Update(driver);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
