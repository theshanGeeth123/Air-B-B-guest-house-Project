using System.ComponentModel.DataAnnotations;

namespace GuestHouse_Dynamic.Models
{
    public class PropertyListing
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a name for the room.")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 60 characters")]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal PricePerNight { get; set; }

        [Required(ErrorMessage = "Please provide an image filename or URL.")]
        public string ImageUrl { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Capacity must be between 1 and 20 people")]
        public int Capacity { get; set; }
    }
}