using GreenGo.Models;
using GreenGo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace GreenGo.Controllers
{
    public class HomeController : Controller
    {
        private readonly DestinationApiService _apiService = new DestinationApiService();

        
        public ActionResult Index()
        {
            return View();
        }

       
        public async Task<ActionResult> Home(string query)
        {
            var apiPlaces = await _apiService.GetAllDestinationsAsync();

            if (!string.IsNullOrEmpty(query))
            {
                query = query.ToLower().Trim();
                apiPlaces = apiPlaces.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(query)) ||
                    (p.City != null && p.City.ToLower().Contains(query))
                ).ToList();
            }

            var mappedPlaces = apiPlaces.Select(p => new PlaceViewModel
            {
                Id = p.Id,
                Name = p.Name,
                City = p.City,
                ImageUrl = p.ImageUrl,
                Rating = (decimal)p.Rating, 
                TotalReviews = p.TotalReviews
            }).ToList();

            var topAttractions = mappedPlaces
                .OrderByDescending(p => p.Rating)
                .ThenByDescending(p => p.TotalReviews)
                .Take(6)
                .ToList();

            var viewModel = new HomeViewModel
            {
                AllPlaces = mappedPlaces,
                TopAttractions = topAttractions
            };

            ViewBag.CurrentFilter = query;

            return View("Home", viewModel);
        }


        public ActionResult About() { return View(); }
        public ActionResult Categories() { return View(); }
        public ActionResult Contact() { return View(); }
        public ActionResult PrivacyPolicy() { return View(); }
        public ActionResult GeneralTerms() { return View(); }
        public ActionResult Tips() { return View(); }
        public ActionResult Cities() { return View(); }



        public async Task<ActionResult> MuseumTopAttractions()
        {
            var allPlaces = await _apiService.GetAllDestinationsAsync();

           
            var museums = allPlaces
                .Where(p => p.Type != null && p.Type.ToLower().Contains("museum"))
                .OrderByDescending(p => p.Rating)
                .Take(30)
                .Select(p => new PlaceViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    City = p.City,
                    ImageUrl = p.ImageUrl,
                    Rating = (decimal)p.Rating,
                    TotalReviews = p.TotalReviews
                }).ToList();

           
            var parks = allPlaces
                .Where(p => p.Type != null && (p.Type.ToLower().Contains("park") || p.Type.ToLower().Contains("nature")))
                .OrderByDescending(p => p.Rating)
                .Take(30)
                .Select(p => new PlaceViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    City = p.City,
                    ImageUrl = p.ImageUrl,
                    Rating = (decimal)p.Rating,
                    TotalReviews = p.TotalReviews
                }).ToList();

            var model = new TopAttractionsViewModel
            {
                TopMuseums = museums,
                TopParks = parks
            };

            return View(model);
        }
    }
}