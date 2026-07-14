using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ahl_AlHayya.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IAuthRepository.
    /// Only communicates with the database — no business logic here.
    /// </summary>
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Driver)
                .Include(u => u.Passenger)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByPhoneAsync(string phone)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _context.Users.AnyAsync(u => u.PhoneNumber == phone);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Driver> CreateDriverAsync(Driver driver)
        {
            await _context.Drivers.AddAsync(driver);
            await _context.SaveChangesAsync();
            return driver;
        }

        public async Task<Passenger> CreatePassengerAsync(Passenger passenger)
        {
            await _context.Passengers.AddAsync(passenger);
            await _context.SaveChangesAsync();
            return passenger;
        }

        public async Task<Vehicle> CreateVehicleAsync(Vehicle vehicle)
        {
            await _context.Vehicles.AddAsync(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName);
        }

        public async Task<VehicleType?> GetVehicleTypeByNameAsync(string typeName)
        {
            return await _context.VehicleTypes
                .FirstOrDefaultAsync(v => v.TypeName == typeName);
        }

        public async Task<VehicleType?> GetDefaultVehicleTypeAsync()
        {
            return await _context.VehicleTypes.FirstOrDefaultAsync();
        }
    }
}
