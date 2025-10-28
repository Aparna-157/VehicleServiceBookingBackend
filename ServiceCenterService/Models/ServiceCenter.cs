using System.ComponentModel.DataAnnotations;

namespace ServiceCenterService.Models
{
    public class ServiceCenter
    {
        [Key]
        public int ServiceCenterId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100, ErrorMessage = "Location can't be longer than 100 characters")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Contact is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string Contact { get; set; }

        public bool IsDeleted { get; set; } = false;
        public ICollection<Mechanic> Mechanics { get; set; }
    }
}
