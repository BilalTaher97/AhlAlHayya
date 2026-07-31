using Ahl_AlHayya.Models;

namespace Ahl_AlHayya.Services.Interfaces
{
    public interface IPassengerService
    {
        Task<(bool Success, string? ErrorMessage)> CreateBookingRequestAsync(int userId, BookingRequestViewModel model);
        Task<(bool Success, string? ErrorMessage)> CreateShipmentRequestAsync(int userId, CreateShipmentViewModel model);
        Task<(bool Success, string? ErrorMessage)> CreateDepositRequestAsync(int userId, PassengerDepositViewModel model);
        Task<PassengerOrdersViewModel> GetPassengerOrdersAsync(int userId);
    }
}
