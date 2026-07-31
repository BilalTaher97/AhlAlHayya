using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    /// <summary>
    /// Contract for authentication business logic.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user (Passenger or Driver depending on vehicle info provided).
        /// Returns (success, errorMessage).
        /// </summary>
        Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterViewModel model);

        /// <summary>
        /// Validates credentials and returns the authenticated User, or null on failure.
        /// </summary>
        Task<User?> LoginAsync(string email, string password);

        /// <summary>
        /// Returns true if the given email is already registered.
        /// </summary>
        Task<bool> IsEmailTakenAsync(string email);

        /// <summary>
        /// Returns true if the given phone number is already registered.
        /// </summary>
        Task<bool> IsPhoneTakenAsync(string phone);

        /// <summary>
        /// Registers a driver using the simplified driver registration form.
        /// </summary>
        Task<(bool Success, string? ErrorMessage)> RegisterDriverSimplifiedAsync(DriverRegisterViewModel model);

        /// <summary>
        /// Logs in a driver using either phone number or email.
        /// </summary>
        Task<User?> LoginDriverAsync(string identifier, string password);

        /// <summary>
        /// Logs in an admin specifically using email.
        /// </summary>
        Task<User?> LoginAdminAsync(string email, string password);

        /// <summary>
        /// Registers a user (Passenger) using the simplified user registration form.
        /// </summary>
        Task<(bool Success, string? ErrorMessage)> RegisterUserSimplifiedAsync(UserRegisterViewModel model);

        /// <summary>
        /// Logs in a user (Passenger) using either phone number or email.
        /// </summary>
        Task<User?> LoginUserAsync(string identifier, string password);
    }
}
