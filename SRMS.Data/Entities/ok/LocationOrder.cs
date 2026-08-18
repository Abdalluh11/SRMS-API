
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("LocationOrder")]
    public partial class LocationOrder : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[ForeignKey(nameof(OrderMenu))]
        public override int Id { get; set; }

        public int OrderMenuId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        // public bool? IsActive { get; set; }


        //[InverseProperty(nameof(OrderMenu.LocationOrder))]
        //public virtual OrderMenu OrderMenu { get; set; } = null!;
    }
}
