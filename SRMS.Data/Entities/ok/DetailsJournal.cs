
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("DetailsJournal")]
    public partial class DetailsJournal : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }


        [Column(TypeName = "text")]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Credit { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Debit { get; set; }

        //[ForeignKey(nameof(JournalEntry))]
        public int JournalEntryId { get; set; } 

        //[ForeignKey(nameof(Account))]
        public int AccountId { get; set; } 

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(Account.DetailsJournals))]
        //public virtual Account Account { get; set; } = null!;


        //[InverseProperty(nameof(JournalEntry.DetailsJournals))]
        //public virtual JournalEntry JournalEntry { get; set; } = null!;

    }
}
