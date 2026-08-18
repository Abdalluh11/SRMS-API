using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;


// ok ok 
//[PrimaryKey("Id", "Phone")]
[Table("PartiesPhone")]
public partial class PartiesPhone : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    //[ForeignKey(nameof(Party))]
    public override int Id { get; set; } 

    //[Key]
    //[StringLength(255)]
    public string Phone { get; set; } = string.Empty;
    public int PartyId { get; set; }

    // public bool? IsActive { get; set; }

    //// Party ok
    //[InverseProperty(nameof(Party.PartiesPhones))]
    //public virtual Party Party { get; set; } = null!;
}
