using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    // ok ok
    //[PrimaryKey("Id", "City", "Street", "ApartmentNumber")]
    [Table("PartiesAddress")]
    public partial class PartiesAddress : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[ForeignKey(nameof(Party))]
        public override int Id { get; set; }
        public int PartyId { get; set; }

        //[Key]
        //[StringLength(255)]
        public string City { get; set; } = string.Empty;

        //[Key]
        //[StringLength(255)]
        public string Street { get; set; } = string.Empty;

        //[Key]
        //[StringLength(255)]
        public string ApartmentNumber { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }


        //// Party ok
        //[InverseProperty(nameof(Party.PartiesAddresses))]
        //public virtual Party Party { get; set; } = null!;
    }
}
