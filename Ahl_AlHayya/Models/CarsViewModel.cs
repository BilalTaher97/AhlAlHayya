using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ahl_AlHayya.Models
{
    public class CarsViewModel
    {
        public List<VehicleItemViewModel> Vehicles { get; set; } = new();
        public AddVehicleViewModel AddForm { get; set; } = new();
        public List<VehicleTypeOption> VehicleTypes { get; set; } = new();
    }

    public class VehicleItemViewModel
    {
        public int VehicleId    { get; set; }
        public string Brand     { get; set; } = null!;
        public string Model     { get; set; } = null!;
        public string PlateNumber { get; set; } = null!;
        public string Color     { get; set; } = null!;
        public int    ProductionYear { get; set; }
        public string TypeName  { get; set; } = null!;
        public string TypeIcon  { get; set; } = null!; // fa icon class
    }

    public class AddVehicleViewModel
    {
        [Required(ErrorMessage = "يرجى اختيار نوع المركبة.")]
        public int VehicleTypeId { get; set; }

        [Required(ErrorMessage = "يرجى إدخال الماركة.")]
        [MaxLength(100)]
        public string Brand { get; set; } = null!;

        [Required(ErrorMessage = "يرجى إدخال الموديل.")]
        [MaxLength(100)]
        public string Model { get; set; } = null!;

        [Required(ErrorMessage = "يرجى إدخال رقم اللوحة.")]
        [MaxLength(20)]
        public string PlateNumber { get; set; } = null!;

        [MaxLength(50)]
        public string? Color { get; set; }

        [Range(1990, 2030, ErrorMessage = "يرجى إدخال سنة صنع صحيحة.")]
        public int? ProductionYear { get; set; }
    }

    public class VehicleTypeOption
    {
        public int    Id   { get; set; }
        public string Name { get; set; } = null!;
    }
}
