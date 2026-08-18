using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    // ok ok 
    [Table("Session")]
    public class Session : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(User))]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string TableNumber { get; set; } = string.Empty;

        //[ForeignKey(nameof(FeedbackSource))]
        public int FeedbackSourceId { get; set; }

        [StringLength(255)]
        public bool Status { get; set; }
        

        // public bool? IsActive { get; set; }

        //// User 
        //[InverseProperty(nameof(User.Session))]
        //public virtual User User { get; set; } = null!;

        //// FeedbackSource
        //[InverseProperty(nameof(FeedbackSource.Session))]
        //public virtual FeedbackSource FeedbackSource { get; set; } = null!;
    }
}