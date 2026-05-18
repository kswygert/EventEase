
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class EventModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id must be a positive integer.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(300, MinimumLength = 2, ErrorMessage = "Location must be between 2 and 300 characters.")]
        public string Location { get; set; } = string.Empty;

        /// <summary>Returns true when all required fields contain valid data.</summary>
        public bool IsValid =>
            Id > 0 &&
            !string.IsNullOrWhiteSpace(Name) &&
            Name.Length >= 2 &&
            Date != default &&
            !string.IsNullOrWhiteSpace(Location) &&
            Location.Length >= 2;
    }
}
