using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Kitchen")]
    public partial class Kitchen : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override int Id { get; set; } 
     

        // Sub Inventory ok
        //[ForeignKey(nameof(SubInventory))]        // 2
        public int SubInventoryId { get; set; } 


        //[ForeignKey(nameof(ProductionManager))]              // 3
        public int ManageId { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string Description { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }


        //// user ok ok 
        //[InverseProperty(nameof(User.Kitchen))]            // 1
        //public virtual User User { get; set; } = null!;


        //// ok
        //[InverseProperty(nameof(SubInventory.Kitchen))]          // 2
        //public virtual SubInventory SubInventory { get; set; } = null!;


        //// production Manager ok
        //[InverseProperty(nameof(ProductionManager.Kitchen))]     // 3
        //public virtual ProductionManager ProductionManager { get; set; } = null!;


        ////  KitchenDepartment ok
        //[InverseProperty(nameof(KitchenDepartment.Kitchen))]
        //public virtual ICollection<KitchenDepartment> KitchenDepartments { get; set; } = new List<KitchenDepartment>();


    }
}
