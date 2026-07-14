using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Shipment
{
    public int ShipmentId { get; set; }

    public int PassengerId { get; set; }

    public int? DriverId { get; set; }

    public string? PickupLocation { get; set; }

    public string? Destination { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Driver? Driver { get; set; }

    public virtual Passenger Passenger { get; set; } = null!;
}
