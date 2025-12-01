using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace GreenGo.Models
{
    public class Place
    {
        // --- MAPPED PROPERTIES (Data comes from API) ---
        [JsonProperty("destinationId")]
        public int Id { get; set; }
        [JsonProperty("cityName")]
        public string City { get; set; }
        [JsonProperty("categoryName")]
        public string Type { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("averageRating")]
        public double Rating { get; set; }
        public int TotalReviews { get; set; }

        // --- IMAGE PROPERTIES (Now simple strings) ---
        [JsonProperty("photos")]
        public string ImageUrl { get; set; }

        [JsonProperty("galleryImages")]
        public string GalleryImagesRaw { get; set; }

        // --- PRICING & HOURS ---
        [JsonProperty("requiresPayment")]
        public bool RequiresPayment { get; set; }
        [JsonIgnore]
        public bool IsFree => !RequiresPayment;
        [JsonProperty("entranceFee")]
        public decimal? Price { get; set; }
        [JsonProperty("priceLabel")]
        public string PriceLabel { get; set; }
        [JsonProperty("hoursDaily")]
        public string HoursDaily { get; set; }
        [JsonProperty("hoursNotice")]
        public string HoursNotice { get; set; }

        // --- CONTACT & MAPS ---
        [JsonProperty("contactPhone")]
        public string ContactPhone { get; set; }
        [JsonProperty("contactEmail")]
        public string ContactEmail { get; set; }
        [JsonProperty("googleMapsEmbedUrl")]
        public string GoogleMapsEmbedUrl { get; set; }
        [JsonProperty("latitude")]
        public double Latitude { get; set; }
        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        // --- LISTS ---
        [JsonProperty("highlights")]
        public string HighlightsRaw { get; set; }
        [JsonProperty("includedServices")]
        public string IncludedServicesRaw { get; set; }

        // --- Helper properties to split lists (no path fixing) ---
        public List<string> Highlights =>
            string.IsNullOrEmpty(HighlightsRaw) ? new List<string>() : HighlightsRaw.Split('|').Select(s => s.Trim()).ToList();

        public List<string> IncludedServices =>
            string.IsNullOrEmpty(IncludedServicesRaw) ? new List<string>() : IncludedServicesRaw.Split('|').Select(s => s.Trim()).ToList();

        public List<string> GalleryImages =>
            string.IsNullOrEmpty(GalleryImagesRaw)
            ? new List<string>()
            : GalleryImagesRaw.Split('|').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();

        // --- MAPPED LISTS ---
        [JsonProperty("activities")]
        public List<Activity> Activities { get; set; } = new List<Activity>();

        [JsonProperty("availabilities")]
        public List<Availability> Availabilities { get; set; } = new List<Availability>();

        // --- UNMAPPED PROPERTIES ---
        public string PriceAdult { get; set; }
        public string LocationText { get; set; }
        public string Icon { get; set; }
        public int RatingCount { get; set; }
        public string Currency { get; set; }


    }

    // --- ACTIVITY & AVAILABILITY ---
    public class Activity
    {
        [JsonProperty("activityId")]
        public int ActivityId { get; set; }
        [JsonProperty("activityName")]
        public string Name { get; set; }
        [JsonProperty("fee")]
        public decimal Price { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; } // Now a simple string
    }

    public class Availability
    {
        [JsonProperty("dayOfWeek")]
        public string DayOfWeek { get; set; }
        [JsonProperty("startTime")]
        public TimeSpan StartTime { get; set; }
        [JsonProperty("endTime")]
        public TimeSpan EndTime { get; set; }
        [JsonProperty("isAvailable")]
        public bool IsAvailable { get; set; }
    }

    // This can be removed if it's not used anywhere
    public class AllPlaces
    {
        public List<PlaceViewModel> Places { get; set; }
    }
}