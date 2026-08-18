
using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("PosSale")]
public partial class PosSale : BaseEntity
{

    // ok ok
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //[ForeignKey(nameof(User))]
    public override int Id { get; set; }    // 1

    //[ForeignKey(nameof(PaymentMethod))]
    public int PaymentMethodId { get; set; }    // 2

    //[ForeignKey(nameof(Account))]
    public int AccountId { get; set; }       // 3

    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    [StringLength(255)]
    public string Type { get; set; } = string.Empty;

    // public bool? IsActive { get; set; }

    //// User
    //[InverseProperty(nameof(User.PosSale))]
    //public virtual User User { get; set; } = null!;

    //// Account
    //[InverseProperty(nameof(Account.PosSale))]
    //public virtual Account Account { get; set; } = null!;

    //// OrderPayVia
    //[InverseProperty(nameof(OrderPayVia.PosSale))]
    //public virtual ICollection<OrderPayVia> OrderPayVias { get; set; } = new List<OrderPayVia>();


    //// Payment method ok

    //[InverseProperty(nameof(PaymentMethod.PosSale))]
    //public virtual PaymentMethod PaymentMethod { get; set; } = null!;


    //// pos Cashier
    //[InverseProperty(nameof(PosCashier.PosSale))]
    //public virtual ICollection<PosCashier> PosCashiers { get; set; } = new List<PosCashier>();


}
