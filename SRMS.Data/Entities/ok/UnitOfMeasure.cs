
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("UnitOfMeasure")]
    public partial class UnitOfMeasure : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string Name { get; set; } = string.Empty;
        // public bool? IsActive { get; set; }

        public string symbol { get; set; } = string.Empty;

        //[InverseProperty(nameof(Ingredient.U_M))]
        //public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();


    }
}
