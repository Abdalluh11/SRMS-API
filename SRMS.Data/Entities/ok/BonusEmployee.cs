using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("BonusEmployee")]
    public partial class BonusEmployee : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Amount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? BounsDate { get; set; }

        [StringLength(255)]
        public string Reason { get; set; } = string.Empty;


        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Employee.BonusEmployees))]
        //public virtual Employee Employee { get; set; } = null!;
    }
}