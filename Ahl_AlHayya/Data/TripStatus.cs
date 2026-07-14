using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class TripStatus
{
    public int TripStatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
