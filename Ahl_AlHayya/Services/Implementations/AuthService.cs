using Ahl_AlHayya.Data;
using Ahl_AlHayya.Models;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Services.Interfaces;

namespace Ahl_AlHayya.Services.Implementations
{
    /// <summary>
    /// Authentication business logic: registration, login, password hashing,
    /// image persistence, and role assignment.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AuthService> _logger;

        // Role name constants — must match exact values stored in the Roles table
        private const string RolePassenger = "Passenger";
        private const string RoleDriver    = "Driver";

        public AuthService(
            IAuthRepository authRepository,
            IWebHostEnvironment env,
            ILogger<AuthService> logger)
        {
            _authRepository = authRepository;
            _env = env;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Registration
        // ─────────────────────────────────────────────────────────────────

        public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                // 1. Uniqueness checks
                if (await _authRepository.EmailExistsAsync(model.Email))
                    return (false, "البريد الإلكتروني مستخدم بالفعل.");

                if (await _authRepository.PhoneExistsAsync(model.Phone))
                    return (false, "رقم الهاتف مستخدم بالفعل.");

                // 2. Determine role based on whether vehicle info was supplied
                bool isDriver = HasVehicleInfo(model);
                string roleName = isDriver ? RoleDriver : RolePassenger;

                Role? role = await _authRepository.GetRoleByNameAsync(roleName);
                if (role == null)
                    return (false, $"الدور '{roleName}' غير موجود في قاعدة البيانات. يرجى التحقق من إعداد البيانات الأساسية.");

                // 3. Save profile image
                string? profileImagePath = null;
                if (model.Avatar != null && model.Avatar.Length > 0)
                    profileImagePath = await SaveImageAsync(model.Avatar, "profiles");

                // 4. Create User entity
                var user = new User
                {
                    FullName     = model.FullName,
                    Email        = model.Email,
                    PhoneNumber  = model.Phone,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    ProfileImage = profileImagePath,
                    RoleId       = role.RoleId,
                    IsActive     = false,
                    CreatedAt    = DateTime.UtcNow
                };

                user = await _authRepository.CreateUserAsync(user);

                // 5. Create the role-specific record
                if (isDriver)
                    await RegisterDriverAsync(user.UserId, model);
                else
                    await _authRepository.CreatePassengerAsync(new Passenger { UserId = user.UserId });

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email {Email}", model.Email);
                return (false, "حدث خطأ أثناء إنشاء الحساب. يرجى المحاولة مرة أخرى.");
            }
        }

        // ─────────────────────────────────────────────────────────────────
        //  Login
        // ─────────────────────────────────────────────────────────────────

        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _authRepository.GetUserByEmailAsync(email);

            if (user == null || !user.IsActive)
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Uniqueness helpers
        // ─────────────────────────────────────────────────────────────────

        public Task<bool> IsEmailTakenAsync(string email) =>
            _authRepository.EmailExistsAsync(email);

        public Task<bool> IsPhoneTakenAsync(string phone) =>
            _authRepository.PhoneExistsAsync(phone);

        // ─────────────────────────────────────────────────────────────────
        //  Private helpers
        // ─────────────────────────────────────────────────────────────────

        /// <summary>Returns true if the user provided at least one vehicle field.</summary>
        private static bool HasVehicleInfo(RegisterViewModel model) =>
            !string.IsNullOrWhiteSpace(model.CarMake)     ||
            !string.IsNullOrWhiteSpace(model.CarModel)    ||
            !string.IsNullOrWhiteSpace(model.LicensePlate)||
            model.CarYear.HasValue;

        /// <summary>Creates the Driver record and optionally a Vehicle record.</summary>
        private async Task RegisterDriverAsync(int userId, RegisterViewModel model)
        {
            // Save ID images
            string? idFrontPath = model.IdFront?.Length > 0
                ? await SaveImageAsync(model.IdFront!, "ids") : null;
            string? idBackPath  = model.IdBack?.Length  > 0
                ? await SaveImageAsync(model.IdBack!,  "ids") : null;

            var driver = new Driver
            {
                UserId        = userId,
                LicenseNumber = model.LicensePlate,
                IsAvailable   = true,
                Rating        = 5.00m
            };

            driver = await _authRepository.CreateDriverAsync(driver);

            // Create vehicle only if meaningful data was provided
            if (!string.IsNullOrWhiteSpace(model.LicensePlate) ||
                !string.IsNullOrWhiteSpace(model.CarMake))
            {
                VehicleType? vehicleType = null;

                if (!string.IsNullOrWhiteSpace(model.CarType))
                    vehicleType = await _authRepository.GetVehicleTypeByNameAsync(model.CarType);

                vehicleType ??= await _authRepository.GetDefaultVehicleTypeAsync();

                if (vehicleType != null)
                {
                    var vehicle = new Vehicle
                    {
                        DriverId       = driver.DriverId,
                        VehicleTypeId  = vehicleType.VehicleTypeId,
                        Brand          = model.CarMake,
                        Model          = model.CarModel,
                        PlateNumber    = model.LicensePlate,
                        ProductionYear = model.CarYear,
                        Color          = null  // not captured in the form
                    };

                    await _authRepository.CreateVehicleAsync(vehicle);
                }
            }
        }

        /// <summary>Saves an uploaded file to wwwroot/uploads/{subfolder} and returns the relative URL.</summary>
        private async Task<string> SaveImageAsync(IFormFile file, string subfolder)
        {
            string uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", subfolder);
            Directory.CreateDirectory(uploadsRoot);

            string extension = Path.GetExtension(file.FileName);
            string fileName  = $"{Guid.NewGuid()}{extension}";
            string fullPath  = Path.Combine(uploadsRoot, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            // Return the relative URL usable in <img> tags
            return $"/uploads/{subfolder}/{fileName}";
        }

        // ─────────────────────────────────────────────────────────────────
        //  Simplified Driver Registration
        // ─────────────────────────────────────────────────────────────────
        public async Task<(bool Success, string? ErrorMessage)> RegisterDriverSimplifiedAsync(DriverRegisterViewModel model)
        {
            try
            {
                // Unique email check (if email is provided)
                if (!string.IsNullOrWhiteSpace(model.Email) && await _authRepository.EmailExistsAsync(model.Email))
                    return (false, "البريد الإلكتروني مستخدم بالفعل.");

                // Unique phone check
                if (await _authRepository.PhoneExistsAsync(model.Phone))
                    return (false, "رقم الهاتف مستخدم بالفعل.");

                Role? role = await _authRepository.GetRoleByNameAsync(RoleDriver);
                if (role == null)
                    return (false, "دور السائق (Driver) غير موجود في قاعدة البيانات.");

                // Save license and car registration documents
                string? licensePath = model.LicenseFile != null && model.LicenseFile.Length > 0
                    ? await SaveImageAsync(model.LicenseFile, "ids") : null;
                string? regPath = model.RegistrationFile != null && model.RegistrationFile.Length > 0
                    ? await SaveImageAsync(model.RegistrationFile, "ids") : null;

                // Create User entity (email can be null/empty, which is fine since SQL allows null emails)
                var user = new User
                {
                    FullName     = model.FullName,
                    Email        = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email,
                    PhoneNumber  = model.Phone,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    ProfileImage = null, // simplified form does not have profile picture
                    RoleId       = role.RoleId,
                    IsActive     = true,
                    CreatedAt    = DateTime.UtcNow
                };

                user = await _authRepository.CreateUserAsync(user);

                // Create Driver record
                var driver = new Driver
                {
                    UserId        = user.UserId,
                    LicenseNumber = licensePath ?? "رخصة قيادة مرفوعة",
                    IsAvailable   = true,
                    Rating        = 5.00m
                };
                driver = await _authRepository.CreateDriverAsync(driver);

                // Try to parse car details from description (e.g. "Toyota Prius 2020")
                string brand = model.CarDescription;
                string carModel = "سيارة سائق";
                int? year = null;

                var parts = model.CarDescription.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    // If last part is a 4-digit number, assume it's the year
                    if (parts.Length > 1 && int.TryParse(parts[parts.Length - 1], out int parsedYear) && parsedYear >= 1990 && parsedYear <= 2030)
                    {
                        year = parsedYear;
                        brand = parts[0];
                        carModel = string.Join(' ', parts.Skip(1).Take(parts.Length - 2));
                    }
                    else
                    {
                        brand = parts[0];
                        if (parts.Length > 1)
                        {
                            carModel = string.Join(' ', parts.Skip(1));
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(carModel)) carModel = "سيارة سائق";

                VehicleType? defaultType = await _authRepository.GetDefaultVehicleTypeAsync();
                if (defaultType != null)
                {
                    var vehicle = new Vehicle
                    {
                        DriverId       = driver.DriverId,
                        VehicleTypeId  = defaultType.VehicleTypeId,
                        Brand          = brand,
                        Model          = carModel,
                        PlateNumber    = regPath ?? "لوحة غير محددة",
                        ProductionYear = year,
                        Color          = "غير محدد"
                    };
                    await _authRepository.CreateVehicleAsync(vehicle);
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during simplified driver registration for phone {Phone}", model.Phone);
                return (false, "حدث خطأ أثناء تقديم طلب الانضمام.");
            }
        }

        // ─────────────────────────────────────────────────────────────────
        //  Driver Login (Phone or Email)
        // ─────────────────────────────────────────────────────────────────
        public async Task<User?> LoginDriverAsync(string identifier, string password)
        {
            User? user = null;
            identifier = identifier.Trim();

            if (identifier.Contains("@"))
            {
                user = await _authRepository.GetUserByEmailAsync(identifier);
            }
            else
            {
                user = await _authRepository.GetUserByPhoneAsync(identifier);
            }

            if (user == null || !user.IsActive)
                return null;

            // Verify that the user has the Driver role
            if (user.Role?.RoleName != RoleDriver)
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Admin Login (Email only)
        // ─────────────────────────────────────────────────────────────────
        public async Task<User?> LoginAdminAsync(string email, string password)
        {
            var user = await _authRepository.GetUserByEmailAsync(email.Trim());

            if (user == null || !user.IsActive)
                return null;

            // Verify that the user has the Admin role
            if (user.Role?.RoleName != "Admin")
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }
        // ─────────────────────────────────────────────────────────────────
        //  User (Passenger) Registration
        // ─────────────────────────────────────────────────────────────────
        public async Task<(bool Success, string? ErrorMessage)> RegisterUserSimplifiedAsync(UserRegisterViewModel model)
        {
            try
            {
                if (await _authRepository.EmailExistsAsync(model.Email))
                    return (false, "البريد الإلكتروني مستخدم بالفعل.");

                if (await _authRepository.PhoneExistsAsync(model.PhoneNumber))
                    return (false, "رقم الهاتف مستخدم بالفعل.");

                Role? role = await _authRepository.GetRoleByNameAsync(RolePassenger);
                if (role == null)
                    return (false, "دور المستخدم العادي غير موجود في قاعدة البيانات.");

                var user = new User
                {
                    FullName     = model.FullName,
                    Email        = model.Email,
                    PhoneNumber  = model.PhoneNumber,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    ProfileImage = null,
                    RoleId       = role.RoleId,
                    IsActive     = true, // Normal users are typically active by default
                    CreatedAt    = DateTime.UtcNow
                };

                user = await _authRepository.CreateUserAsync(user);

                // Create Passenger record
                await _authRepository.CreatePassengerAsync(new Passenger { UserId = user.UserId });

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for email {Email}", model.Email);
                return (false, "حدث خطأ أثناء إنشاء الحساب.");
            }
        }

        // ─────────────────────────────────────────────────────────────────
        //  User (Passenger) Login
        // ─────────────────────────────────────────────────────────────────
        public async Task<User?> LoginUserAsync(string identifier, string password)
        {
            User? user = null;
            identifier = identifier.Trim();

            if (identifier.Contains("@"))
            {
                user = await _authRepository.GetUserByEmailAsync(identifier);
            }
            else
            {
                user = await _authRepository.GetUserByPhoneAsync(identifier);
            }

            if (user == null || !user.IsActive)
                return null;

            // Only Passengers (and Admins) may log in through the user portal
            if (user.Role?.RoleName == RoleDriver)
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }
    }
}
