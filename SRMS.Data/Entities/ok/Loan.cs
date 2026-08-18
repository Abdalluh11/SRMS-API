using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Loan")]
    public partial class Loan : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? LoanAmount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? LoanDate { get; set; }

        [StringLength(255)]
        public string RepaymentPlan { get; set; } = string.Empty;

        //[ForeignKey(nameof(EmployeeGives))]
        public int EmployeeGivesId { get; set; } 

        //[ForeignKey(nameof(EmployeeTakes))]
        public int EmployeeTakesId { get; set; } 

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.LoanEmployeeGives))]
        //public virtual Employee EmployeeGives { get; set; } = null!;


        //[InverseProperty(nameof(Employee.LoanEmployeeTakes))]
        //public virtual Employee EmployeeTakes { get; set; } = null!;
    }
}
