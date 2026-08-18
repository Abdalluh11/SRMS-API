using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

[Table("SalaryDue")]
public partial class SalaryDue : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public override int Id { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PayPeriodStart { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PayPeriodEnd { get; set; }

    public int EmployeeGivesId { get; set; }

    public int EmployeeReceivesId { get; set; } 

    // public bool? IsActive { get; set; }

    //[ForeignKey(nameof(EmployeeGivesId))]
    //[InverseProperty(nameof(Employee.SalaryDueEmployeeGives))]
    //public virtual Employee EmployeeGives { get; set; } = null!;

    //[ForeignKey(nameof(EmployeeReceivesId))]
    //[InverseProperty(nameof(Employee.SalaryDueEmployeeReceives))]
    //public virtual Employee EmployeeReceives { get; set; } = null!;
}
