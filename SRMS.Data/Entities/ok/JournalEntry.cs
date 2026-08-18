using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("JournalEntry")]
    public partial class JournalEntry : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 


        [Column(TypeName = "datetime")]
        public DateTime? Date { get; set; }

        [Column(TypeName = "text")]
        public string Description { get; set; } = string.Empty;

        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; } 

        // public bool? IsActive { get; set; }

        //[InverseProperty(nameof(DetailsJournal.JournalEntry))]
        //public virtual ICollection<DetailsJournal> DetailsJournals { get; set; } = new List<DetailsJournal>();


        //[InverseProperty(nameof(Employee.JournalEntries))]
        //public virtual Employee Employee { get; set; } = null!;
    }
}
