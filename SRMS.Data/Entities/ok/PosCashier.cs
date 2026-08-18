using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    // ok ok 
    //[PrimaryKey("PosId", "CashierId", "Id")]
    [Table("PosCashier")]
    public partial class PosCashier : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        //[Key]
        //[ForeignKey(nameof(Cashier))]
        public int CashierId { get; set; } 

        //[Key]
        //[ForeignKey(nameof(PosSale))]
        public int PosId { get; set; } 

        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        // public bool? IsActive { get; set; }

        //// Cashier 
        //[InverseProperty(nameof(Cashier.PosCashiers))]
        //public virtual Cashier Cashier { get; set; } = null!;


        //// pos sale ok
        //[InverseProperty(nameof(PosSale.PosCashiers))]
        //public virtual PosSale PosSale { get; set; } = null!;
    }
}
