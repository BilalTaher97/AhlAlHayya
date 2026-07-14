using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Rating
{
    public int RatingId { get; set; }

    public int BookingId { get; set; }

    public int PassengerId { get; set; }

    public int DriverId { get; set; }

    public int? Stars { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual Driver Driver { get; set; } = null!;

    public virtual Passenger Passenger { get; set; } = null!;
}
