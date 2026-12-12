using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("Product")]
public partial class Product : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public override int Id { get; set; }

   
    [Column(TypeName = "nvarchar(max)")]
    public string? Description { get; set; }

    [StringLength(255)]
    public string? Name { get; set; }

    [Column(TypeName = "text")]
    public string ImageUrl { get; set; } = string.Empty;

    //[ForeignKey(nameof(KitchenDepartment))]
    public int KitchenDepartmentId { get; set; }

    //[InverseProperty(nameof(KitchenDepartment.Products))]
    //public virtual KitchenDepartment KitchenDepartment { get; set; } = null!;

    // public bool? IsActive { get; set; }

    //// Cooking Patches
    //[InverseProperty(nameof(CookingPatch.Product))]
    //public virtual ICollection<CookingPatch> CookingPatches { get; set; } = new List<CookingPatch>();

    //// Product Size
    //[InverseProperty(nameof(ProductSize.Product))]
    //public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
}
