using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Attendance")]
    public partial class Attendance : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }
        public bool? StatusFlag { get; set; }



        [Column(TypeName = "datetime")]
        public DateTime? DateAttend { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CheckInTime { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CheckOutTime { get; set; }

        //[ForeignKey(nameof(HasAttendance))]
        public int HasAttendanceId { get; set; } 

        public bool? IsAbsent { get; set; }

        // public bool? IsActive { get; set; }

        //// Attendance Has
        //[InverseProperty(nameof(Employee.AttendanceHas))]
        //public virtual Employee HasAttendance { get; set; } = null!;

       
    }

}