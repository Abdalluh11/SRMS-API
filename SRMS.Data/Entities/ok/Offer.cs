
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Offer")]
    public partial class Offer : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string OfferName { get; set; } = string.Empty;

        [StringLength(255)]
        public string OfferType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? DiscountValue { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime EndDate { get; set; }

        public int? MinOrderThreshol { get; set; }

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(OfferProductSize.Offer))]
        //public virtual ICollection<OfferProductSize> OfferProductSizes { get; set; } = new List<OfferProductSize>();
    }
}
