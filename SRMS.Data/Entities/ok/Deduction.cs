using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities

{
    [Table("Deduction")]
    public partial class Deduction : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string Reason { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime? DateDeduction { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? DeductionAmount { get; set; }

        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.Deductions))]
        //public virtual Employee EmployeeHave { get; set; } = null!;

    }
}
