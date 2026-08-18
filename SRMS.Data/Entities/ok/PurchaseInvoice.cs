
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("PurchaseInvoice")]
public partial class PurchaseInvoice : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public override int Id { get; set; } 

    [StringLength(255)]
    public string Status { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? AmountPayed { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateInvoice { get; set; }

    //// public bool? IsActive { get; set; }

    //[InverseProperty(nameof(Purchase.PurchaseInvoice))]
    //public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
