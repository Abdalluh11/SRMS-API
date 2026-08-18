using SRMS.Data.Commons;
using SRMS.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    public class PagePermission : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; }

        //[ForeignKey(nameof(Page))]
        public int PageId { get; set; }

        public Permissions Permission { get; set; }

        //// Navigation Property

        //[InverseProperty(nameof(Page.PagePermissions))]
        //public virtual Page Page { get; set; } = null!;
    }
}