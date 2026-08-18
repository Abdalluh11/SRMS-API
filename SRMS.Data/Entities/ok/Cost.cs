using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Cost")]
    public partial class Cost : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Amount { get; set; }

        [StringLength(255)]
        public string StatusPayment { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime? CostDate { get; set; }

        [StringLength(255)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? AmountPayed { get; set; }

        //[ForeignKey(nameof(Employee))]
        public int EmployeeAdds { get; set; } 

        // public bool? IsActive { get; set; }

        // inverse Employee
        //[InverseProperty(nameof(Employee.Costs))]
        //public virtual Employee Employee { get; set; } = null!;

        //// inverse Cooking Patche
        //[InverseProperty(nameof(CookingPatch.Cost))]
        //public virtual CookingPatch? CookingPatch { get; set; }
    }
}