using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Admin")]
    public partial class Admin : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override int Id { get; set; }

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Employee.Admin))]
        //public virtual Employee Employee { get; set; } = null!;

    }
}