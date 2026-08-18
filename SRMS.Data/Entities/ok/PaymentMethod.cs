using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    // ok ok
    [Table("PaymentMethod")]
    public partial class PaymentMethod : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Bank.PaymentMethod))]
        //public virtual Bank? Bank { get; set; }


        //[InverseProperty(nameof(PosSale.PaymentMethod))]
        //public virtual PosSale PosSale { get; set; } = null!;
    }
}
