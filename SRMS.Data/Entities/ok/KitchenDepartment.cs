using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("KitchenDepartment")]
    public partial class KitchenDepartment : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(User))]
        public override int Id { get; set; } // 1


        //[ForeignKey(nameof(SubInventory))]
        public int SubInventoryId { get; set; }   // 2


        [StringLength(255)]
        public string Name { get; set; } = string.Empty;


        //[ForeignKey(nameof(Kitchen))]
        public int KitchenId { get; set; }      // 3

        // public bool? IsActive { get; set; }


        //// user ok
        //[InverseProperty(nameof(User.KitchenDepartment))]   // 1
        //public virtual User User { get; set; } = null!;

        //// Sub Inventory ok ok
        //[InverseProperty(nameof(SubInventory.KitchenDepartment))]  // 2
        //public virtual SubInventory SubInventory { get; set; } = null!;

        //// kitchen ok ok
        //[InverseProperty(nameof(Kitchen.KitchenDepartments))]       // 3
        //public virtual Kitchen Kitchen { get; set; } = null!;

        //// Product Many ok ok
        //[InverseProperty(nameof(Product.KitchenDepartment))]
        //public virtual ICollection<Product> Products { get; set; } = new List<Product>();


    }
}
