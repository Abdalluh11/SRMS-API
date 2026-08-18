using EntityFrameworkCore.EncryptColumn.Attribute;
using Microsoft.AspNetCore.Identity;
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities.Identity
{
    public class User : IdentityUser<int>, IAuditableEntity, ISoftDelete
    {
        public User()
        {
            //UserRefreshTokens = new HashSet<UserRefreshToken>();
            SystemUser = string.Empty;

        }
        
        public bool? IsActive { get; set; }

        [StringLength(255)]
        public string SystemUser { get; set; } = string.Empty;

        [EncryptColumn]
        public string Code { get; set; } = string.Empty;

        ////// UserRefreshTokens ok
        //[InverseProperty(nameof(UserRefreshToken.User))]
        //public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; }

        ////// Session -> children         ok
        //[InverseProperty(nameof(Session.User))]
        //public virtual Session? Session { get; set; }


        //////Party -> children ok
        //[InverseProperty(nameof(Party.User))]
        //public virtual Party? Party { get; set; }


        ////// Kithchen -> children        ok ok
        //[InverseProperty(nameof(Kitchen.User))]
        //public virtual Kitchen? Kitchen { get; set; }


        ////// KitchenDepartment -> children     ok
        //[InverseProperty(nameof(KitchenDepartment.User))]
        //public virtual KitchenDepartment? KitchenDepartment { get; set; }


        ////// mainInventory  ok ok 
        //[InverseProperty(nameof(MainInventory.User))]
        //public virtual MainInventory? MainInventory { get; set; }

        ////// PosSale ok ok 
        //[InverseProperty(nameof(PosSale.User))]
        //public virtual PosSale? PosSale { get; set; }


        //[InverseProperty(nameof(Notification.Receiver))]
        //public virtual ICollection<Notification> NotificationReceiver { get; set; } = new List<Notification>();


        //[InverseProperty(nameof(Notification.Sender))]
        //public virtual ICollection<Notification> NotificationSender { get; set; } = new List<Notification>();
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get ; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }


        //[ForeignKey(nameof(role))]
        public int? RoleId { get; set; }

        //[InverseProperty(nameof(Role.Users))]
        //public virtual Role? role { get; set; } 
    }
}
