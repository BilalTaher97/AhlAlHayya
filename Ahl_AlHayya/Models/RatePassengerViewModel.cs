using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ahl_AlHayya.Models
{
    public class RatePassengerViewModel
    {
        [Required(ErrorMessage = "الرجاء اختيار الراكب")]
        public int SelectedBookingId { get; set; }

        [Required(ErrorMessage = "الرجاء اختيار التقييم بالنجوم")]
        [Range(1, 5, ErrorMessage = "التقييم يجب أن يكون بين 1 و 5 نجوم")]
        public int Stars { get; set; }

        public string Comment { get; set; }

        public List<SelectListItem> RecentPassengers { get; set; } = new List<SelectListItem>();
    }
}
