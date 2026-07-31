using Ahl_AlHayya.Data;

namespace Ahl_AlHayya.Repositories.Interfaces
{
    public interface IPassengerRepository
    {
        Task<Passenger?> GetPassengerByUserIdAsync(int userId);
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Trip> CreateTripAsync(Trip trip);
        Task<int> GetPendingBookingStatusIdAsync();
        Task<int> GetPendingTripStatusIdAsync();
        Task<IEnumerable<Booking>> GetBookingsByPassengerIdAsync(int passengerId);
        Task<Shipment> CreateShipmentAsync(Shipment shipment);
        Task<DepositRequest> CreateDepositRequestAsync(DepositRequest request);
        Task<IEnumerable<DepositRequest>> GetDepositRequestsByUserIdAsync(int userId);
    }
}
