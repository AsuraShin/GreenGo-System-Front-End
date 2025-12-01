using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GreenGo.Models
{
    public class HomeViewModel
    {
        public List<PlaceViewModel> TopAttractions { get; set; }
        public List<PlaceViewModel> AllPlaces { get; set; }
    }
    public class PlaceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string ImageUrl { get; set; }
        public decimal Rating { get; set; }

        // --- ADD THIS MISSING LINE ---
        public int TotalReviews { get; set; }
    }
}