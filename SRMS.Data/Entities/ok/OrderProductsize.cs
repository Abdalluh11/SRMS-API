using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    //[PrimaryKey("OrderId", "ProductSizeId", "Id")]
    [Table("OrderProductsize")]
    public partial class OrderProductsize : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        //[Key]
        //[ForeignKey(nameof(ProductSize))]
        public int ProductSizeId { get; set; }

        //[Key]
        //[ForeignKey(nameof(OrderMenu))]
        public int OrderId { get; set; } 

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? TotalPrice { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Quantity { get; set; }

        [StringLength(255)]
        public string StatusProduct { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }

        //// OrderMenu
        //[InverseProperty(nameof(OrderMenu.OrderProductsizes))]
        //public virtual OrderMenu OrderMenu { get; set; } = null!;

        //// ProductSize

        //[InverseProperty(nameof(ProductSize.OrderProductsizes))]
        //public virtual ProductSize ProductSize { get; set; } = null!;
    }

}
