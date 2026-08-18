using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Notification")]
    public partial class Notification : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [Column(TypeName = "text")]
        public string Message { get; set; } = string.Empty;

        [StringLength(255)]
        public string Status { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime? SentAt { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReadAt { get; set; }


        //[ForeignKey(nameof(Sender))]
        public int SenderId { get; set; }  // 1


        //[ForeignKey(nameof(Receiver))]
        public int ReceiverId { get; set; }      // 2

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(User.NotificationSender))]      // 1
        //public virtual User Sender { get; set; } = null!;


        //[InverseProperty(nameof(User.NotificationReceiver))] // 2
        //public virtual User Receiver { get; set; } = null!;




    }
}
