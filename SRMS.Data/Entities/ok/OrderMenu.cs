using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("OrderMenu")]
    public partial class OrderMenu : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 


        [StringLength(255)]
        public string PaymentStatus { get; set; } = string.Empty;

        public bool IsPaymentSimulated { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? OrderDate { get; set; }

        [StringLength(255)]
        public string OrderType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? TotalAmount { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? NetAmount { get; set; }

        [StringLength(255)]
        public string Status { get; set; } = null!;


        //[ForeignKey(nameof(DeliveryPerson))]
        public int? DeliveryPersonId { get; set; }

        // public bool? IsActive { get; set; }


        //// Delivery Person
        //[InverseProperty(nameof(DeliveryPerson.OrderMenus))]
        //public virtual DeliveryPerson DeliveryPerson { get; set; } = null!;

        //// Feedback from Session Or From Customer
        //[InverseProperty(nameof(Feedback.OrderMenu))]
        //public virtual Feedback? Feedback { get; set; }

        //// Location Order
        //[InverseProperty(nameof(LocationOrder.OrderMenu))]
        //public virtual LocationOrder? LocationOrder { get; set; }

        //// Order Pay Via
        //[InverseProperty(nameof(OrderPayVia.OrderMenu))]
        //public virtual ICollection<OrderPayVia> OrderPayVias { get; set; } = new List<OrderPayVia>();

        //// Order Product Size
        //[InverseProperty(nameof(OrderProductsize.OrderMenu))]
        //public virtual ICollection<OrderProductsize> OrderProductsizes { get; set; } = new List<OrderProductsize>();
    }
}
