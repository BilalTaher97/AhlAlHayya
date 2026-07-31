using System.Collections.Generic;

namespace Ahl_AlHayya.Models
{
    public class RatingViewModel
    {
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public List<ReviewItemViewModel> Reviews { get; set; } = new List<ReviewItemViewModel>();
    }

    public class ReviewItemViewModel
    {
        public string PassengerName { get; set; }
        public int Stars { get; set; }
        public string Comment { get; set; }
        public string TimeAgo { get; set; }
    }
}
