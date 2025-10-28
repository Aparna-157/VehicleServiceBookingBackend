using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenterService.Models
{
    public class MechanicServiceType
    {
       
            [Key]
            public int Id { get; set; }

            [Required]
            public int MechanicId { get; set; }

            [Required]
            public int ServiceTypeId { get; set; }

            [ForeignKey("MechanicId")]
            public Mechanic Mechanic { get; set; }

            [ForeignKey("ServiceTypeId")]
            public ServiceType ServiceType { get; set; }
        
    
}
}
