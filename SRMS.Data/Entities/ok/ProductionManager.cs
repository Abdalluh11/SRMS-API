using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{  // ok ok 

    [Table("ProductionManager")]
    public partial class ProductionManager : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(Employee))]
        public override int Id { get; set; }

        // public bool? IsActive { get; set; }

        //// Kitchen
        //[InverseProperty(nameof(Kitchen.ProductionManager))]
        //public virtual Kitchen? Kitchen { get; set; }

        //// Employee
        //[InverseProperty(nameof(Employee.ProductionManager))]
        //public virtual Employee Employee { get; set; } = null!;
    }
}