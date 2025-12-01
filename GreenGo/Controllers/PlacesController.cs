using GreenGo.Models;
using GreenGo.Services; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace GreenGo.Controllers
{
    public class PlacesController : Controller
    {
     
        private readonly DestinationApiService _apiService = new DestinationApiService();

        public async Task<ActionResult> CitySummary(string city)
        {
            if (string.IsNullOrEmpty(city))
            {
                return HttpNotFound("City not specified.");
            }

            var allPlaces = await _apiService.GetAllDestinationsAsync();

            var cityPlaces = allPlaces
                .Where(p => p.City != null && p.City.IndexOf(city, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (!cityPlaces.Any())
            {
                return HttpNotFound("No places found for " + city);
            }

            ViewBag.CityName = city;
            return View(cityPlaces);
        }

        public async Task<ActionResult> Details(int id)
        {
            var place = await _apiService.GetDestinationByIdAsync(id);

            if (place == null)
            {
                return HttpNotFound("Place not found.");
            }

            return View(place);
        }
    }
}