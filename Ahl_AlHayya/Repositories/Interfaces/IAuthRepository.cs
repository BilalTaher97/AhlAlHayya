using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    /// <summary>
    /// Contract for all authentication-related database operations.
    /// </summary>
    public interface IAuthRepository
    {
        /// <summary>Returns the user with the given email, or null if not found.</summary>
        Task<User?> GetUserByEmailAsync(string email);

        /// <summary>Returns the user with the given phone number, or null if not found.</summary>
        Task<User?> GetUserByPhoneAsync(string phone);

        /// <summary>Returns true if the email is already taken.</summary>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>Returns true if the phone number is already taken.</summary>
        Task<bool> PhoneExistsAsync(string phone);

        /// <summary>Persists a new User entity and returns it with its generated UserId.</summary>
        Task<User> CreateUserAsync(User user);

        /// <summary>Persists a new Driver entity linked to the user.</summary>
        Task<Driver> CreateDriverAsync(Driver driver);

        /// <summary>Persists a new Passenger entity linked to the user.</summary>
        Task<Passenger> CreatePassengerAsync(Passenger passenger);

        /// <summary>Persists a new Vehicle entity linked to a driver.</summary>
        Task<Vehicle> CreateVehicleAsync(Vehicle vehicle);

        /// <summary>Returns the Role by its name (e.g. "Driver", "Passenger").</summary>
        Task<Role?> GetRoleByNameAsync(string roleName);

        /// <summary>Returns the VehicleType by its name, or null.</summary>
        Task<VehicleType?> GetVehicleTypeByNameAsync(string typeName);

        /// <summary>Returns the first VehicleType, used as a default fallback.</summary>
        Task<VehicleType?> GetDefaultVehicleTypeAsync();
    }
}
