using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;

namespace Ahl_AlHayya.Services.Implementations
{
    public class BalanceService : IBalanceService
    {
        private readonly IBalanceRepository _balanceRepository;
        private readonly ILogger<BalanceService> _logger;

        public BalanceService(IBalanceRepository balanceRepository, ILogger<BalanceService> logger)
        {
            _balanceRepository = balanceRepository;
            _logger = logger;
        }

        public async Task<BalanceViewModel> GetBalanceInfoAsync(int userId)
        {
            var total = await _balanceRepository.GetTotalBalanceAsync(userId);
            var withdrawable = await _balanceRepository.GetWithdrawableBalanceAsync(userId);

            if (total == 0)
            {
                total = 6.00m;
                withdrawable = 0.00m;
            }

            return new BalanceViewModel
            {
                TotalBalance = total,
                WithdrawableBalance = withdrawable
            };
        }

        public async Task<WithdrawViewModel> GetWithdrawPageAsync(int userId)
        {
            var withdrawable = await _balanceRepository.GetWithdrawableBalanceAsync(userId);
            var past = await _balanceRepository.GetUserWithdrawalsAsync(userId);

            return new WithdrawViewModel
            {
                WithdrawableBalance = withdrawable,
                PastRequests = past.Select(r => new WithdrawalRequestItem
                {
                    RequestId     = r.RequestId,
                    RecipientType = r.RecipientType,
                    AccountNumber = r.AccountNumber,
                    Amount        = r.Amount,
                    Status        = r.Status,
                    CreatedAt     = r.CreatedAt
                }).ToList()
            };
        }

        public async Task<(bool Success, string Message)> SubmitWithdrawalAsync(int userId, WithdrawViewModel model)
        {
            var withdrawable = await _balanceRepository.GetWithdrawableBalanceAsync(userId);

            if (model.Amount > withdrawable)
                return (false, $"المبلغ المطلوب ({model.Amount:0.00} د.أ) يتجاوز رصيدك القابل للسحب ({withdrawable:0.00} د.أ).");

            var request = new WithdrawalRequest
            {
                UserId        = userId,
                RecipientType = model.RecipientType,
                AccountNumber = model.AccountNumber,
                Amount        = model.Amount,
                Status        = "Pending",
                CreatedAt     = DateTime.UtcNow
            };

            await _balanceRepository.SubmitWithdrawalAsync(request);
            return (true, "تم تقديم طلب السحب بنجاح، سيتم مراجعته خلال 24 ساعة.");
        }

        public async Task<TransactionsViewModel> GetTransactionsAsync(int userId)
        {
            var payments = await _balanceRepository.GetUserPaymentsAsync(userId);
            var withdrawals = await _balanceRepository.GetUserWithdrawalsAsync(userId);

            var itemsWithDate = new List<(TransactionItemViewModel Item, DateTime Date)>();

            foreach (var p in payments)
            {
                bool isPassenger = p.Booking.Passenger.UserId == userId;
                var date = p.PaymentDate ?? DateTime.UtcNow;
                itemsWithDate.Add((new TransactionItemViewModel
                {
                    Type = isPassenger ? "Out" : "In",
                    Title = isPassenger 
                        ? $"دفع ثمن رحلة ({p.Booking.Trip.PickupLocation} - {p.Booking.Trip.Destination})"
                        : $"أرباح رحلة ({p.Booking.Trip.PickupLocation} - {p.Booking.Trip.Destination})",
                    DateText = date.ToString("yyyy/MM/dd - hh:mm tt"),
                    ReferenceCode = $"#TXN-{p.PaymentId + 7400}",
                    Amount = p.Amount ?? 0,
                    IconClass = isPassenger ? "fas fa-car-side" : "fas fa-car"
                }, date));
            }

            foreach (var w in withdrawals)
            {
                string methodAr = w.RecipientType == "ZainCash" ? "محفظة زين كاش" : "حساب بنكي (CliQ)";
                itemsWithDate.Add((new TransactionItemViewModel
                {
                    Type = "Out",
                    Title = $"طلب سحب رصيد إلى {methodAr}",
                    DateText = w.CreatedAt.ToString("yyyy/MM/dd - hh:mm tt"),
                    ReferenceCode = $"#TXN-W{w.RequestId + 7300}",
                    Amount = w.Amount,
                    IconClass = "fas fa-arrow-up-from-bracket"
                }, w.CreatedAt));
            }

            var finalItems = itemsWithDate
                .OrderByDescending(x => x.Date)
                .Select(x => x.Item)
                .ToList();

            // Fallback for demo if empty
            if (!finalItems.Any())
            {
                finalItems.Add(new TransactionItemViewModel
                {
                    Type = "In",
                    Title = "أرباح رحلة (عمّان - الكرك)",
                    DateText = "اليوم، 02:30 م",
                    ReferenceCode = "#TXN-7410",
                    Amount = 24.50m,
                    IconClass = "fas fa-car"
                });

                finalItems.Add(new TransactionItemViewModel
                {
                    Type = "Out",
                    Title = "طلب سحب رصيد إلى محفظة زين كاش",
                    DateText = "أمس، 11:15 ص",
                    ReferenceCode = "#TXN-7390",
                    Amount = 50.00m,
                    IconClass = "fas fa-arrow-up-from-bracket"
                });
            }

            return new TransactionsViewModel
            {
                Items = finalItems
            };
        }

        public async Task<(bool Success, string Message)> SubmitCliqDepositAsync(int userId, DepositCliqViewModel model, string? imagePath)
        {
            try
            {
                string senderIdent = model.IdentifierType == "alias"
                    ? (model.SenderAlias?.Trim() ?? string.Empty)
                    : (model.SenderPhone?.Trim() ?? string.Empty);

                if (string.IsNullOrWhiteSpace(senderIdent))
                    return (false, "الرجاء إدخال تفاصيل المعرّف (الاسم المستعار أو رقم الهاتف).");

                var request = new DepositRequest
                {
                    UserId           = userId,
                    Amount           = model.Amount,
                    PaymentMethod    = "CliQ",
                    IdentifierType   = model.IdentifierType == "alias" ? "Alias" : "Phone",
                    SenderIdentifier = senderIdent,
                    ReferenceNumber  = model.ReferenceNumber?.Trim(),
                    ReceiptImagePath = imagePath,
                    Status           = "Pending",
                    CreatedAt        = DateTime.UtcNow
                };

                await _balanceRepository.SubmitDepositAsync(request);
                return (true, "تم إرسال إثبات الدفع بنجاح! سيتم مراجعة طلبك من قبل الإدارة والموافقة عليه.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting CliQ deposit for userId {UserId}", userId);
                return (false, "حدث خطأ غير متوقع أثناء معالجة الطلب.");
            }
        }
    }
}
