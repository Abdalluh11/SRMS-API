using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    public class OtherEmployee : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override int Id { get; set; } 
        //[ForeignKey(nameof(Employee))]

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Employee.OtherEmployee))]
        //public virtual Employee Employee { get; set; } = null!;
    }
}
