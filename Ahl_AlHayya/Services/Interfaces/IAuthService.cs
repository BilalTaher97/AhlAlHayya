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
    }
}
