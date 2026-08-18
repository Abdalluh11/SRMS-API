using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("Page")]
    public partial class Page : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string Path { get; set; } = string.Empty;

        [StringLength(255)]
        public string NameComponent { get; set; } = string.Empty;

        //[InverseProperty(nameof(RoleCreatGroupPage.Page))]
        //public virtual ICollection<RoleCreatGroupPage> RoleCreatGroupPages { get; set; } = new List<RoleCreatGroupPage>();
        //// public bool? IsActive { get; set; }


        //[InverseProperty(nameof(PagePermission.Page))]
        //public virtual ICollection<PagePermission> PagePermissions { get; set; } = new List<PagePermission>();


    }
}