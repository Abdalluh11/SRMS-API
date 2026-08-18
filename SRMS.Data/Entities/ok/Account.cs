using SRMS.Data.Commons;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SRMS.Data.Entities
{

    [Table("Account")]
    public partial class Account : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        //[DefaultValue(null)]
        //[ForeignKey(nameof(ParentAccount))]
        public int? ParentAccountId { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        [DefaultValue(0)]
        public decimal? Balance { get; set; }

        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]

        public string Type { get; set; } = string.Empty;


        ////Supplier
        //[InverseProperty(nameof(Supplier.Account))]
        //public virtual Supplier? Supplier { get; set; }


       //// Employee
       //[InverseProperty(nameof(Employee.Account))]
       // public virtual Employee? Employee { get; set; }

        ////  Inventory
        //[InverseProperty(nameof(Inventory.Account))]
        //public virtual Inventory? Inventory { get; set; }

        //// Pos Sale
        //[InverseProperty(nameof(PosSale.Account))]
        //public virtual PosSale? PosSale { get; set; }

        //// Details Journal
        //[InverseProperty(nameof(DetailsJournal.Account))]
        //public virtual ICollection<DetailsJournal> DetailsJournals { get; set; } = new List<DetailsJournal>();

        //// Parent Account
        //[InverseProperty(nameof(Account.InverseParentAccount))]
        //public virtual Account? ParentAccount { get; set; }

        //// Inverse Parent Account 
        //[InverseProperty(nameof(Account.ParentAccount))]
        //public virtual ICollection<Account> InverseParentAccount { get; set; } = new List<Account>();

        // public bool? IsActive { get; set; }
    }

}
