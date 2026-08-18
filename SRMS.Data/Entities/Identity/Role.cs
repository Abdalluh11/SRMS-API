using Microsoft.AspNetCore.Identity;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities.Identity
{
    public class Role : IdentityRole<int>, IAuditableEntity, ISoftDelete
    {


        [StringLength(255)]
        public string SystemType { get; set; } = string.Empty;
        //public bool? IsActive { get; set; }

        
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }

        //[InverseProperty(nameof(User.role))]
        //public virtual ICollection<User> Users { get; set; } = new List<User>();

        //[InverseProperty(nameof(Group.Role))]
        //public virtual ICollection<Group> Groups { get; set; } = new List<Group>();


        //[InverseProperty(nameof(RoleCreatGroupPage.Role))]
        //public virtual ICollection<RoleCreatGroupPage> RoleCreatGroupPages { get; set; } = new List<RoleCreatGroupPage>();

        //[InverseProperty(nameof(RolePermission.role))]
        //public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    }
}
