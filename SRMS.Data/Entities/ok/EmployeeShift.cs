using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    //[PrimaryKey("ShiftId", "EmployeeId", "Id")]
    [Table("EmployeeShift")]
    public partial class EmployeeShift : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 


        //[Key]
        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; } 

        //[Key]
        //[ForeignKey(nameof(Shift))]
        public int ShiftId { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.EmployeeShifts))]
        //public virtual Employee Employee { get; set; } = null!;


        //[InverseProperty(nameof(Shift.EmployeeShifts))]
        //public virtual Shift Shift { get; set; } = null!;

    }
}
