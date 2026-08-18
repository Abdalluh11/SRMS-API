using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Cashier")]
    public partial class Cashier : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(Employee))]
        public override int Id { get; set; }

        public bool TakeAwayFlag { get; set; }

        public bool LocalFlag { get; set; }

        // public bool? IsActive { get; set; }

        //public virtual Employee Employee { get; set; } = null!;

        //[InverseProperty(nameof(PosCashier.Cashier))]
        //public virtual ICollection<PosCashier> PosCashiers { get; set; } = new List<PosCashier>();
    }
}