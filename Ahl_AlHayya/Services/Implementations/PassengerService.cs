using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;

namespace Ahl_AlHayya.Services.Implementations
{
    public class PassengerService : IPassengerService
    {
        private readonly IPassengerRepository _passengerRepository;
        private readonly ILogger<PassengerService> _logger;

        public PassengerService(IPassengerRepository passengerRepository, ILogger<PassengerService> logger)
        {
            _passengerRepository = passengerRepository;
            _logger = logger;
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateBookingRequestAsync(int userId, BookingRequestViewModel model)
        {
            try
            {
                var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId);
                if (passenger == null)
                    return (false, "لم يتم العثور على حساب الراكب.");

                // Create a trip request (no driver assigned yet — Pending)
                var tripStatusId = await _passengerRepository.GetPendingTripStatusIdAsync();
                var trip = new Trip
                {
                    DriverId = 1, // Placeholder — will be assigned by admin/system
                    PickupLocation = model.PickupLocation,
                    Destination = model.Destination,
                    TripDate = model.TripDate,
                    Price = null, // Will be set later
                    TripStatusId = tripStatusId
                };

                trip = await _passengerRepository.CreateTripAsync(trip);

                // Create the booking linked to this trip
                var bookingStatusId = await _passengerRepository.GetPendingBookingStatusIdAsync();
                var booking = new Booking
                {
                    TripId = trip.TripId,
                    PassengerId = passenger.PassengerId,
                    BookingDate = DateTime.UtcNow,
                    Seats = 1,
                    BookingStatusId = bookingStatusId
                };

                await _passengerRepository.CreateBookingAsync(booking);

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking request for user {UserId}", userId);
                return (false, "حدث خطأ أثناء إنشاء طلب الحجز.");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateShipmentRequestAsync(int userId, CreateShipmentViewModel model)
        {
            try
            {
                var passenger = await _passengerRepository.GetPassengerByUserIdAsync(userId);
                if (passenger == null)
                    return (false, "لم يتم العثور على حساب الراكب.");

                // Map payment type and details
                string paymentDetailsText = "";
                string paymentMethodText = "";
                if (model.PaymentMethod == "wallet")
                {
                    paymentMethodText = "محفظة إلكترونية";
                    paymentDetailsText = model.WalletNumber ?? "غير محدد";
                }
                else if (model.PaymentMethod == "card")
                {
                    paymentMethodText = "بطاقة بنكية";
                    paymentDetailsText = model.CardNumber ?? "غير محدد";
                }
                else if (model.PaymentMethod == "bank")
                {
                    paymentMethodText = "حساب بنكي (IBAN)";
                    paymentDetailsText = model.BankIBAN ?? "غير محدد";
                }

                // Format description to store all necessary shipment details cleanly
                string formattedDescription = $"نوع الشحنة: {model.ItemDetails} | الوزن: {model.Weight} كجم | طريقة الدفع: {paymentMethodText} | تفاصيل الدفع: {paymentDetailsText}";

                var shipment = new Shipment
                {
                    PassengerId = passenger.PassengerId,
                    DriverId = null, // No driver assigned initially
                    PickupLocation = model.PickupLocation,
                    Destination = model.Destination,
                    Description = formattedDescription,
                    Price = null, // Set by system later
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                await _passengerRepository.CreateShipmentAsync(shipment);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating shipment request for user {UserId}", userId);
                return (false, "حدث خطأ أثناء إنشاء طلب الشحن.");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateDepositRequestAsync(int userId, PassengerDepositViewModel model)
        {
            try
            {
                var request = new DepositRequest
                {
                    UserId = userId,
                    Amount = model.Amount,
                    PaymentMethod = model.PaymentMethod,
                    IdentifierType = "Phone",
                    SenderIdentifier = "N/A",
                    Notes = model.Notes,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                await _passengerRepository.CreateDepositRequestAsync(request);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating deposit request for user {UserId}", userId);
                return (false, "حدث خطأ أثناء إرسال طلب الشحن.");
            }
        }

        public async Task<PassengerOrdersViewModel> GetPassengerOrdersAsync(int userId)
        {
            var requests = await _passengerRepository.GetDepositRequestsByUserIdAsync(userId);
            var viewModel = new PassengerOrdersViewModel
            {
                PreviousOrders = requests.Select(r => new DepositOrderItem
                {
                    RequestId = r.RequestId,
                    Amount = r.Amount,
                    PaymentMethod = r.PaymentMethod,
                    Status = r.Status,
                    Notes = r.Notes,
                    CreatedAt = r.CreatedAt
                }).ToList()
            };

            return viewModel;
        }
    }
}
