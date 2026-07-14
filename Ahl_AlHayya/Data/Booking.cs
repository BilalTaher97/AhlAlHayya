using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Booking
{
    public int BookingId { get; set; }

    public int TripId { get; set; }

    public int PassengerId { get; set; }

    public DateTime? BookingDate { get; set; }

    public int? Seats { get; set; }

    public int BookingStatusId { get; set; }

    public virtual BookingStatus BookingStatus { get; set; } = null!;

    public virtual Passenger Passenger { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual Trip Trip { get; set; } = null!;
}
