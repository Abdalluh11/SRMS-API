using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Group")]
    public partial class Group : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public override int Id { get; set; }

        //[ForeignKey(nameof(ParentGroup))]
        public int? ParentGroupId { get; set; } 

        //[ForeignKey(nameof(Role))]
        public int RoleId { get; set; } 

        [StringLength(255)]
        public string TitleEn { get; set; } = string.Empty;

        [StringLength(255)]
        public string Icon { get; set; } = string.Empty;

        public int OrderIndex { get; set; }

        public bool InNavbar { get; set; }

        public bool InSidebar { get; set; }

        // public bool? IsActive { get; set; }

        //// Inverse Parent Group
        //[InverseProperty(nameof(Group.ParentGroup))]
        //public virtual ICollection<Group> InverseParentGroup { get; set; } = new List<Group>();

        //// Parent Group
        //[InverseProperty(nameof(Group.InverseParentGroup))]
        //public virtual Group? ParentGroup { get; set; }


        //[InverseProperty(nameof(Role.Groups))]
        //public virtual Role Role { get; set; } = null!;


        //[InverseProperty(nameof(RoleCreatGroupPage.Group))]
        //public virtual ICollection<RoleCreatGroupPage> RoleCreatGroupPages { get; set; } = new List<RoleCreatGroupPage>();
    }
}