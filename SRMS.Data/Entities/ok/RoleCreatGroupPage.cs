using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities;

//[PrimaryKey("PageId", "RoleId", "Id")]
[Table("RoleCreatGroupPage")]
public partial class RoleCreatGroupPage : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public override int Id { get; set; } 


    //[ForeignKey(nameof(Group))]
    public int? GroupId { get; set; } 

    //[Key]
    //[ForeignKey(nameof(Role))]
    public int RoleId { get; set; } 

    //[Key]
    //[ForeignKey(nameof(Page))]
    public int PageId { get; set; } 

    [StringLength(255)]
    public string TitleEn { get; set; } = null!;

    [StringLength(255)]
    public string? Icon { get; set; }

    public bool InSidebar { get; set; }

    public int OrderIndex { get; set; }

    public bool InNavbar { get; set; }

    public string Description { get; set; } = string.Empty;

    public bool AddPermission { get; set; }

    public bool UpdatePermission { get; set; }

    public bool ReadPermission { get; set; }

    public bool DeletePermission { get; set; }

    // public bool? IsActive { get; set; }

    //// Role
    //[InverseProperty(nameof(Role.RoleCreatGroupPages))]
    //public virtual Role Role { get; set; } = null!;

    //// Group
    //[InverseProperty(nameof(Group.RoleCreatGroupPages))]
    //public virtual Group? Group { get; set; }

    //// Page
    //[InverseProperty(nameof(Page.RoleCreatGroupPages))]
    //public virtual Page Page { get; set; } = null!;

}
