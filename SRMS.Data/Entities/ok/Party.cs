using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    //  ok ok 
    [Table("Party")]
    public partial class Party : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[ForeignKey(nameof(User))]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string PartyType { get; set; } = string.Empty;

        [StringLength(255)]
        public string FirstName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;

        [StringLength(255)]
        public string LastName { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }


        //// PartiesAddress ok ok
        //[InverseProperty(nameof(PartiesAddress.Party))]
        //public ICollection<PartiesAddress> PartiesAddresses { get; set; } = new List<PartiesAddress>();


        //// parties Phones ok ok
        //[InverseProperty(nameof(PartiesPhone.Party))]
        //public ICollection<PartiesPhone> PartiesPhones { get; set; } = new List<PartiesPhone>();


        //// User -> Parent ok ok 
        //[InverseProperty(nameof(User.Party))]
        //public virtual User User { get; set; } = null!;


        //// customer -> children ok ok
        //[InverseProperty(nameof(Customer.Party))]
        //public virtual Customer? Customer { get; set; }

        //// Employee   -> children ok ok
        //[InverseProperty(nameof(Employee.Party))]
        //public virtual Employee? Employee { get; set; }

        //// supplier   -> children ok
        //[InverseProperty(nameof(Supplier.Party))]
        //public virtual Supplier? Supplier { get; set; }
    }
}
