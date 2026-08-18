using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("DataRestaurant")]
    public partial class DataRestaurant : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        public int? OrderIndex { get; set; }

        [StringLength(255)]
        public string NameData { get; set; } = string.Empty;

        [StringLength(255)]
        public string ValueData { get; set; } = string.Empty;

        // public bool? IsActive { get; set; }

    }
}