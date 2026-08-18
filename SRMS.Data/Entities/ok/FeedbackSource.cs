using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("FeedbackSource")]
    public partial class FeedbackSource : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        // public bool? IsActive { get; set; }

        //// Customer
        //[InverseProperty(nameof(Customer.FeedbackSource))]
        //public virtual Customer? Customer { get; set; }

        //// Session
        //[InverseProperty(nameof(Session.FeedbackSource))]
        //public virtual Session? Session { get; set; }

        //// Feedback
        //[InverseProperty(nameof(Feedback.FeedbackSource))]
        //public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    }
}
