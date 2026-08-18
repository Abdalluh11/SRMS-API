using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{

    [Table("SystemSetting")]
    public partial class SystemSetting : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 
        public string ResturantName { get; set; } = string.Empty;

        [StringLength(255)]
        public string LogoUrl { get; set; } = string.Empty;

        [StringLength(255)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Currency { get; set; }

        [StringLength(255)]
        public string Address { get; set; } = string.Empty;
        // public bool? IsActive { get; set; }
    }
}
