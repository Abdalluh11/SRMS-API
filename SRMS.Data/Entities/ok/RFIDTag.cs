
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    public class RFIDTag : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        public string number { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime? ProductionDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(255)]
        public string Status { get; set; } = string.Empty;
        // public bool? IsActive { get; set; }

        //[ForeignKey(nameof(Movement))]

        public int MovementId { get; set; }

        //[InverseProperty(nameof(Movement.RFIDTags))]
        //public virtual Movement Movement { get; set; } = null!;
    }
}
