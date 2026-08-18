
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Ingredient")]
    public partial class Ingredient : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string Name { get; set; } = null!;

        public int MinStockLevel { get; set; }

        //[ForeignKey(nameof(U_M_Id))]
        public int U_M_Id { get; set; }

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(Movement.Ingredient))]
        //public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();


        //[InverseProperty(nameof(UnitOfMeasure.Ingredients))]
        //public virtual UnitOfMeasure U_M { get; set; } = null!;



    }
}
