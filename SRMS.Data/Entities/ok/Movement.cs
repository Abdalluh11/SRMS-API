using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Movement")]
    public partial class Movement : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 


        [Column(TypeName = "decimal(18, 0)")]
        public decimal? PricePerUnit { get; set; }


        [StringLength(255)]
        public string TypeMovement { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [StringLength(255)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime? DateMovement { get; set; }

        //[ForeignKey(nameof(Inventory))]
        public int InventoryId { get; set; } 

        //[ForeignKey(nameof(Supplier))]
        public int SupplierId { get; set; } 

        //[ForeignKey(nameof(Ingredient))]
        public int IngredientId { get; set; } 

        // public bool? IsActive { get; set; }


        //// Supplier ok ok 
        //[InverseProperty(nameof(Supplier.Movements))]
        //public virtual Supplier Supplier { get; set; } = null!;

        //// Inventory ok
        //[InverseProperty(nameof(Inventory.Movements))]
        //public virtual Inventory Inventory { get; set; } = null!;

        //// RFID Tag

        //[InverseProperty(nameof(Consum.Movement))]
        //public virtual Consum? Consum { get; set; }


        //// Purchase ok ok -> children
        //[InverseProperty(nameof(Purchase.Movement))]
        //public virtual Purchase? Purchase { get; set; }

        //// Ingredient
        //[InverseProperty(nameof(Ingredient.Movements))]
        //public virtual Ingredient Ingredient { get; set; } = null!;

        //// RFID Tags
        //[InverseProperty(nameof(RFIDTag.Movement))]
        //public virtual ICollection<RFIDTag> RFIDTags { get; set; } = new List<RFIDTag>();

    }
}
