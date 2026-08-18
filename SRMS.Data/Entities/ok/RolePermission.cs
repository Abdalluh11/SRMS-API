using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Entities
{
    //[PrimaryKey("RoleId", "Permission")]
    [Table("RolePermission")]
    public class RolePermission: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[ForeignKey(nameof(role))]
        public override int Id { get; set; }
        public int RoleId { get; set; }
        //[Key]
        public Permissions Permission {  get; set; }

        //// Role
        //[InverseProperty(nameof(Role.RolePermissions))]
        //public virtual Role role { get; set; } = null!;
    }
}
