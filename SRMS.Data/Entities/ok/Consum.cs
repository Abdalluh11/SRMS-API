
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Consum")]
    public partial class Consum : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[ForeignKey(nameof(Movement))]
        public override int Id { get; set; }
        public int MovementId { get; set; }

        //[ForeignKey(nameof(CookingPatch))]
        public int PatchId { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Movement.Consum))]
        //public virtual Movement Movement { get; set; } = null!;


        //[InverseProperty(nameof(CookingPatch.Consums))]
        //public virtual CookingPatch CookingPatch { get; set; } = null!;
    }
}
