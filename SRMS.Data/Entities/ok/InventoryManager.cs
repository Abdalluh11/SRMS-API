using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("InventoryManager")]
    public partial class InventoryManager : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(Employee))]
        public override int Id { get; set; } 

     

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.InventoryManager))]
        //public virtual Employee Employee { get; set; } = null!;


        //[InverseProperty(nameof(MainInventory.InventoryManager))]
        //public virtual MainInventory? MainInventory { get; set; }
    }
}
