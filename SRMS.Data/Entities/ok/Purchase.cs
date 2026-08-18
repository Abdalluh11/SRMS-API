
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("Purchase")]
public partial class Purchase : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //[ForeignKey(nameof(Movement))]
    public override int Id { get; set; } 
    public int MovementId { get; set; }


    //[ForeignKey(nameof(PurchaseInvoice))]
    public int InvoiceId { get; set; } 
    // public bool? IsActive { get; set; }


    //[InverseProperty(nameof(PurchaseInvoice.Purchases))]
    //public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;


    //[InverseProperty(nameof(Movement.Purchase))]
    //public virtual Movement Movement { get; set; } = null!;
}
