using System.ComponentModel.DataAnnotations;

namespace GuestHouse_Dynamic.Models
{
    public class PropertyListing
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // e.g., "The Bilbo Suite"

        public string Description { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public string ImageUrl { get; set; } = string.Empty; // e.g., "bedroom.jpg"

        public int Capacity { get; set; } // How many people can sleep here
    }
}