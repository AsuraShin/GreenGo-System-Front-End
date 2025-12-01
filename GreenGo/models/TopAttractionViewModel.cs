using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GreenGo.Models
{
    public class TopAttractionsViewModel
    {
        public List<PlaceViewModel> TopMuseums { get; set; }
        public List<PlaceViewModel> TopParks { get; set; }
    }
}