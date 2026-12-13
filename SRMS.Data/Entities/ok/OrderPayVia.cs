using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    //[PrimaryKey("PosId", "OrderId", "Id")]
    public partial class OrderPayVia : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        //[Key]
        //[ForeignKey(nameof(OrderMenu))]          // 1
        public int OrderId { get; set; } 

        //[Key]
        //[ForeignKey(nameof(PosSale))]
        public int? PosId { get; set; }

        public int? BankId { get; set; }

        public int? PaymentMethodId { get; set; }

        [StringLength(32)]
        public string PaymentType { get; set; } = "legacy";

        public bool IsPaymentSimulated { get; set; }

        [StringLength(100)]
        public string? GatewayReference { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? PaymentDate { get; set; }

        [StringLength(255)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal Amount { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(OrderMenu.OrderPayVias))]
        //public virtual OrderMenu OrderMenu { get; set; } = null!;


        //[InverseProperty(nameof(PosSale.OrderPayVias))]
        //public virtual PosSale PosSale { get; set; } = null!;
    }
}
