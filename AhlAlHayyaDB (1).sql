CREATE DATABASE AhlAlHayyaDB;
GO

USE AhlAlHayyaDB;
GO

/* ===========================
   Roles
=========================== */
CREATE TABLE Roles(
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

/* ===========================
   Users
=========================== */
CREATE TABLE Users(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) UNIQUE,
    PhoneNumber NVARCHAR(20) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    ProfileImage NVARCHAR(250),
    RoleId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Users_Roles FOREIGN KEY(RoleId) REFERENCES Roles(RoleId)
);

/* ===========================
   Passengers
=========================== */
CREATE TABLE Passengers(
    PassengerId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Passengers_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
);

/* ===========================
   Drivers
=========================== */
CREATE TABLE Drivers(
    DriverId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    LicenseNumber NVARCHAR(100),
    IsAvailable BIT NOT NULL DEFAULT 1,
    Rating DECIMAL(3,2) NOT NULL DEFAULT 5.00,
    CONSTRAINT FK_Drivers_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
);

/* ===========================
   Vehicle Types
=========================== */
CREATE TABLE VehicleTypes(
    VehicleTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(100) NOT NULL UNIQUE
);

/* ===========================
   Vehicles
=========================== */
CREATE TABLE Vehicles(
    VehicleId INT IDENTITY(1,1) PRIMARY KEY,
    DriverId INT NOT NULL,
    VehicleTypeId INT NOT NULL,
    Brand NVARCHAR(100),
    Model NVARCHAR(100),
    PlateNumber NVARCHAR(50) UNIQUE,
    Color NVARCHAR(50),
    ProductionYear INT,
    CONSTRAINT FK_Vehicles_Drivers FOREIGN KEY(DriverId) REFERENCES Drivers(DriverId),
    CONSTRAINT FK_Vehicles_Types FOREIGN KEY(VehicleTypeId) REFERENCES VehicleTypes(VehicleTypeId)
);

/* ===========================
   Status Tables
=========================== */
CREATE TABLE TripStatus(
    TripStatusId INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE BookingStatus(
    BookingStatusId INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE PaymentMethods(
    PaymentMethodId INT IDENTITY(1,1) PRIMARY KEY,
    MethodName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE PaymentStatus(
    PaymentStatusId INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

/* ===========================
   Trips
=========================== */
CREATE TABLE Trips(
    TripId INT IDENTITY(1,1) PRIMARY KEY,
    DriverId INT NOT NULL,
    PickupLocation NVARCHAR(250),
    Destination NVARCHAR(250),
    TripDate DATETIME,
    Price DECIMAL(10,2),
    TripStatusId INT NOT NULL,
    CONSTRAINT FK_Trips_Drivers FOREIGN KEY(DriverId) REFERENCES Drivers(DriverId),
    CONSTRAINT FK_Trips_Status FOREIGN KEY(TripStatusId) REFERENCES TripStatus(TripStatusId)
);

/* ===========================
   Bookings
=========================== */
CREATE TABLE Bookings(
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    TripId INT NOT NULL,
    PassengerId INT NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    Seats INT DEFAULT 1,
    BookingStatusId INT NOT NULL,
    CONSTRAINT FK_Bookings_Trips FOREIGN KEY(TripId) REFERENCES Trips(TripId),
    CONSTRAINT FK_Bookings_Passengers FOREIGN KEY(PassengerId) REFERENCES Passengers(PassengerId),
    CONSTRAINT FK_Bookings_Status FOREIGN KEY(BookingStatusId) REFERENCES BookingStatus(BookingStatusId)
);

/* ===========================
   Payments
=========================== */
CREATE TABLE Payments(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    PaymentMethodId INT NOT NULL,
    PaymentStatusId INT NOT NULL,
    Amount DECIMAL(10,2),
    PaymentDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Payments_Bookings FOREIGN KEY(BookingId) REFERENCES Bookings(BookingId),
    CONSTRAINT FK_Payments_Methods FOREIGN KEY(PaymentMethodId) REFERENCES PaymentMethods(PaymentMethodId),
    CONSTRAINT FK_Payments_Status FOREIGN KEY(PaymentStatusId) REFERENCES PaymentStatus(PaymentStatusId)
);

/* ===========================
   Ratings
=========================== */
CREATE TABLE Ratings(
    RatingId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    PassengerId INT NOT NULL,
    DriverId INT NOT NULL,
    Stars INT CHECK(Stars BETWEEN 1 AND 5),
    Comment NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Ratings_Bookings FOREIGN KEY(BookingId) REFERENCES Bookings(BookingId),
    CONSTRAINT FK_Ratings_Passengers FOREIGN KEY(PassengerId) REFERENCES Passengers(PassengerId),
    CONSTRAINT FK_Ratings_Drivers FOREIGN KEY(DriverId) REFERENCES Drivers(DriverId)
);

/* ===========================
   Notifications
=========================== */
CREATE TABLE Notifications(
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(200),
    Message NVARCHAR(MAX),
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Notifications_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
);

/* ===========================
   Shipments
=========================== */
CREATE TABLE Shipments(
    ShipmentId INT IDENTITY(1,1) PRIMARY KEY,
    PassengerId INT NOT NULL,
    DriverId INT NULL,
    PickupLocation NVARCHAR(250),
    Destination NVARCHAR(250),
    Description NVARCHAR(500),
    Price DECIMAL(10,2),
    Status NVARCHAR(50),
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Shipments_Passengers FOREIGN KEY(PassengerId) REFERENCES Passengers(PassengerId),
    CONSTRAINT FK_Shipments_Drivers FOREIGN KEY(DriverId) REFERENCES Drivers(DriverId)
);

/* ===========================
   Settings
=========================== */
CREATE TABLE Settings(
    SettingId INT IDENTITY(1,1) PRIMARY KEY,
    SettingKey NVARCHAR(100) NOT NULL,
    SettingValue NVARCHAR(MAX)
);

/* Seed Data */
INSERT INTO Roles(RoleName) VALUES ('Admin'),('Driver'),('Passenger');

INSERT INTO VehicleTypes(TypeName)
VALUES ('Sedan'),('SUV'),('Van'),('Bus');

INSERT INTO PaymentMethods(MethodName)
VALUES ('Cash'),('Credit Card');

INSERT INTO TripStatus(StatusName)
VALUES ('Pending'),('Accepted'),('On The Way'),('Completed'),('Cancelled');

INSERT INTO BookingStatus(StatusName)
VALUES ('Pending'),('Confirmed'),('Completed'),('Cancelled');

INSERT INTO PaymentStatus(StatusName)
VALUES ('Pending'),('Paid'),('Failed'),('Refunded');
GO
