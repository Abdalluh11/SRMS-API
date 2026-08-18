using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Feedback")]
    public partial class Feedback : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        public int? FeedbackRating { get; set; }

        [Column(TypeName = "text")]
        public string Comment { get; set; } = null!;

        //[ForeignKey(nameof(OrderMenu))]
        public int OrderId { get; set; } 

        //[ForeignKey(nameof(FeedbackSource))]
        public int FeedbackSourceId { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(FeedbackSource.Feedbacks))]
        //public virtual FeedbackSource FeedbackSource { get; set; } = null!;


        //[InverseProperty(nameof(OrderMenu.Feedback))]
        //public virtual OrderMenu OrderMenu { get; set; } = null!;

    }
}
