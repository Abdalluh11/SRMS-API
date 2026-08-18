using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("DeliveryPerson")]

   
    public partial class DeliveryPerson : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(Employee))]
        public override int Id { get; set; } 
    

        [StringLength(255)]
        public string Status { get; set; } = string.Empty;

        public bool DeliveryTakeaway_Flag { get; set; }

        public bool Waiter_Flag { get; set; }

        [StringLength(255)]
        public string VehicleDetails { get; set; } = string.Empty;

        [StringLength(255)]
        public string LicnseNumber { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.DeliveryPerson))]
        //public virtual Employee Employee { get; set; } = null!;


        //[InverseProperty(nameof(OrderMenu.DeliveryPerson))]
        //public virtual ICollection<OrderMenu> OrderMenus { get; set; } = new List<OrderMenu>();

    }
}
