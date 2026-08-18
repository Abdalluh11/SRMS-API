using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    // ok ok 
    [Table("Bank")]
    public partial class Bank : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[ForeignKey(nameof(PaymentMethod))]
        public override int Id { get; set; }

        public int PaymentMethodId { get; set; }

        [StringLength(255)]
        public string SecretKey { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Balance { get; set; }

        [StringLength(255)]
        public string AccountNumberBank { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }

        //// payment method ok

        //[InverseProperty(nameof(PaymentMethod.Bank))]
        //public virtual PaymentMethod PaymentMethod { get; set; } = null!;
    }
}