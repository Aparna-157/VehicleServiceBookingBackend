using System.ComponentModel.DataAnnotations;

namespace ServiceCenterService.Models
{
    public class ServiceType
    {
        [Key]
        public int ServiceTypeId { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, ErrorMessage = "Description can't be longer than 200 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a non-negative value")]
        public decimal Price { get; set; }

        public bool IsDeleted { get; set; } = false;
        public ICollection<MechanicServiceType> MechanicServiceTypes { get; set; }

    }
}
