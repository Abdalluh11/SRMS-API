
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("CookingPatch")]
    public partial class CookingPatch : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [Column(TypeName = "datetime")]
        public DateTime CookingStartTime { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CookingEndTime { get; set; }

        public int PreparedQuantity { get; set; }

        public int? RemainingQuantity { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SalePeriodStart { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SalePeriodEnd { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Date { get; set; }

        //[ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        //[ForeignKey(nameof(Cost))]
        public int CostId { get; set; } 
        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Consum.CookingPatch))]
        //public virtual ICollection<Consum> Consums { get; set; } = new List<Consum>();


        //// Product
        //[InverseProperty(nameof(Product.CookingPatches))]
        //public virtual Product Product { get; set; } = null!;

        //// Cost Cooking Patching
        //[InverseProperty(nameof(Cost.CookingPatch))]
        //public virtual Cost Cost { get; set; } = null!;
    }
}