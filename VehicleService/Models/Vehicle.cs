using System.ComponentModel.DataAnnotations;

namespace VehicleService.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Make { get; set; }

        [Required, StringLength(50)]
        public string Model { get; set; }

        [Range(1900, 2100)]
        public int Year { get; set; }

        [Required, StringLength(20)]
        public string RegistrationNumber { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}