using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Trip
{
    public int TripId { get; set; }

    public int DriverId { get; set; }

    public string? PickupLocation { get; set; }

    public string? Destination { get; set; }

    public DateTime? TripDate { get; set; }

    public decimal? Price { get; set; }

    public int TripStatusId { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual Driver Driver { get; set; } = null!;

    public virtual TripStatus TripStatus { get; set; } = null!;
}
