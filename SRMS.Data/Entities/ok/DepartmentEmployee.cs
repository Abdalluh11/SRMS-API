using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("DepartmentEmployee")]
    public partial class DepartmentEmployee : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Employee.DepartmentEmployee))]
        //public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    }
}