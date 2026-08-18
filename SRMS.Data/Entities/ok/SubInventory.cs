
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("SubInventory")]
public partial class SubInventory : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    //[ForeignKey(nameof(Inventory))]
    public override int Id { get; set; } 

    // public bool? IsActive { get; set; }

    //// Kitchen Department ok
    //[InverseProperty(nameof(KitchenDepartment.SubInventory))]
    //public virtual KitchenDepartment? KitchenDepartment { get; set; }

    //// Kitchen ok
    //[InverseProperty(nameof(Kitchen.SubInventory))]
    //public virtual Kitchen? Kitchen { get; set; }

    //// Inventory 

    //[InverseProperty(nameof(Inventory.SubInventory))]
    //public virtual Inventory Inventory { get; set; } = null!;
}
