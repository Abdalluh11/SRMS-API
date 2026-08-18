using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    //[PrimaryKey("ProductSizeId", "OfferId", "Id")]
    [Table("OfferProductSize")]
    public partial class OfferProductSize : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        
        public override int Id { get; set; } 

        //[Key]
        //[ForeignKey(nameof(ProductSize))]
        public int ProductSizeId { get; set; } 

        //[Key]
        //[ForeignKey(nameof(Offer))]
        public int OfferId { get; set; } 

        // public bool? IsActive { get; set; }

        //// Offer
        //[InverseProperty(nameof(Offer.OfferProductSizes))]
        //public virtual Offer Offer { get; set; } = null!;

        //// ProductSize
        //[InverseProperty(nameof(ProductSize.OfferProductSizes))]
        //public virtual ProductSize ProductSize { get; set; } = null!;
    }
}
