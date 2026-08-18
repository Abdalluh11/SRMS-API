using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("ProductSize")]
public partial class ProductSize : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public override int Id { get; set; } 

    public int QuantityInUnit { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? BasePrice { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal CostOfGoods { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    //[ForeignKey(nameof(Product))]
    public int ProductId { get; set; }

    // public bool? IsActive { get; set; }


    //// Employee Meals
    //[InverseProperty(nameof(EmployeeMeal.ProductSize))]
    //public virtual ICollection<EmployeeMeal> EmployeeMeals { get; set; } = new List<EmployeeMeal>();

    ////  Offer Product Size
    //[InverseProperty(nameof(OfferProductSize.ProductSize))]
    //public virtual ICollection<OfferProductSize> OfferProductSizes { get; set; } = new List<OfferProductSize>();


    //// Order Product Size
    //[InverseProperty(nameof(OrderProductsize.ProductSize))]
    //public virtual ICollection<OrderProductsize> OrderProductsizes { get; set; } = new List<OrderProductsize>();

    //// Product
    //[InverseProperty(nameof(Product.ProductSizes))]
    //public virtual Product Product { get; set; } = null!;
}
