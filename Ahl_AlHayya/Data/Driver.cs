using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Driver
{
    public int DriverId { get; set; }

    public int UserId { get; set; }

    public string? LicenseNumber { get; set; }

    public string? IdCardImage { get; set; }

    public string? DriverLicenseImage { get; set; }

    public bool IsAvailable { get; set; }

    public decimal Rating { get; set; }

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
