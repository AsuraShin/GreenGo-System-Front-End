using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenGoBackend.Models
{
    public class Destination
    {
        [Key]
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string GoogleMapsEmbedUrl { get; set; } = string.Empty;
        public string PriceAdult { get; set; } = string.Empty;
        public string PriceLabel { get; set; } = string.Empty;
        public string HoursDaily { get; set; } = string.Empty;
        public string HoursNotice { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;

        // Optional JSON arrays
        public string HighlightsJson { get; set; } = string.Empty;
        public string IncludedServicesJson { get; set; } = string.Empty;
        public string GalleryImagesJson { get; set; } = string.Empty;
        public string ActivitiesJson { get; set; } = string.Empty;
        public string RecommendedPlacesJson { get; set; } = string.Empty;
    }
}
