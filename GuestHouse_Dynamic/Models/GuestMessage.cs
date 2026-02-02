using System.ComponentModel.DataAnnotations;

namespace GuestHouse_Dynamic.Models
{
    public class GuestMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please write a message")]
        public string Message { get; set; }

        public DateTime DateSent { get; set; } = DateTime.Now;
    }
}