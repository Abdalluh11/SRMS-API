using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("Supplier")]
public partial class Supplier : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    //[ForeignKey(nameof(Party))]                    // 1
    public override int Id { get; set; } 
    //[ForeignKey(nameof(Account))]               // 2
    public int AccountId { get; set; }

    // public bool? IsActive { get; set; }

    //// Party ok
    //[InverseProperty(nameof(Party.Supplier))]        // 1
    //public virtual Party Party { get; set; } = null!;

    //// Account 
    //[InverseProperty(nameof(Account.Supplier))]        // 2 
    //public virtual Account Account { get; set; } = null!;

    //// Movements
    //[InverseProperty(nameof(Movement.Supplier))]
    //public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();


}
