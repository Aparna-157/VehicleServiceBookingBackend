using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenterService.Models
{
    public class Mechanic
    {
        [Key]
        public int MechanicId { get; set; }

        [Required(ErrorMessage = "ServiceCenterId is required")]
        [ForeignKey("ServiceCenter")]
        public int ServiceCenterId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Expertise is required")]
        [StringLength(100, ErrorMessage = "Expertise can't be longer than 100 characters")]
        public string Expertise { get; set; }

        public bool IsDeleted { get; set; } = false;
        public ICollection<MechanicServiceType> MechanicServiceTypes { get; set; }
    }
}
