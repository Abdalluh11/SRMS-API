using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Customer")]
    public partial class Customer : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(Party))]   // CustomerId  = PartyId = UserId
        public override int Id { get; set; }
  

        //[ForeignKey(nameof(FeedbackSource))]
        public int FeedbackSourceId { get; set; } 


        // public bool? IsActive { get; set; }


        //// party  ok

        //[InverseProperty(nameof(Party.Customer))]
        //public virtual Party Party { get; set; } = null!;

        //// FeedbackSource ok

        //[InverseProperty(nameof(FeedbackSource.Customer))]
        //public FeedbackSource FeedbackSource { get; set; } = null!;

    }
}