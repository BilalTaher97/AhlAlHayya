using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Vehicle
{
    public int VehicleId { get; set; }

    public int DriverId { get; set; }

    public int VehicleTypeId { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? PlateNumber { get; set; }

    public string? Color { get; set; }

    public int? ProductionYear { get; set; }

    public virtual Driver Driver { get; set; } = null!;

    public virtual VehicleType VehicleType { get; set; } = null!;
}
