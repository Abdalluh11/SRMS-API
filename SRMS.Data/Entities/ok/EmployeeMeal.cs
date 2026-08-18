using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    //[PrimaryKey("EmployeeId", "ProductSizeId", "Id")]
    [Table("EmployeeMeal")]
    public partial class EmployeeMeal : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }


        //[Key]
        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; } 

        //[Key]/
        //[ForeignKey(nameof(ProductSize))]
        public int ProductSizeId { get; set; } 

        public int? Quantity { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? CostValue { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateMeal { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Employee.EmployeeMeals))]
        //public virtual Employee Employee { get; set; } = null!;

        //[InverseProperty(nameof(ProductSize.EmployeeMeals))]
        //public virtual ProductSize ProductSize { get; set; } = null!;

    }
}
