using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("MainInventory")]
    public partial class MainInventory : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(User))]
        public override int Id { get; set; } 

        //[ForeignKey(nameof(InventoryManager))]
        public int ManageId { get; set; } 


        //[ForeignKey(nameof(Inventory))]
        public int InventoryId { get; set; } 

        // public bool? IsActive { get; set; }

        //// Manager ok
        //[InverseProperty(nameof(InventoryManager.MainInventory))]
        //public virtual InventoryManager InventoryManager { get; set; } = null!;


        //// user     ok
        //[InverseProperty(nameof(User.MainInventory))]
        //public virtual User User { get; set; } = null!;

        //// Inventory ok
        //[InverseProperty(nameof(Inventory.MainInventory))]
        //public virtual Inventory Inventory { get; set; } = null!;
    }
}
