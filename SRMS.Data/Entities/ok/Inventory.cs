
using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Inventory")]
    public partial class Inventory : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public override int Id { get; set; } 

        [StringLength(255)]
        public string? Name { get; set; }

        [StringLength(255)]
        public string? Location { get; set; }

        [StringLength(255)]
        public string Type { get; set; } = null!;


        //[ForeignKey(nameof(Account))]
        public int AccountId { get; set; } 

        // public bool? IsActive { get; set; }

        //// Main Inventory
        //[InverseProperty(nameof(MainInventory.Inventory))]
        //public virtual MainInventory? MainInventory { get; set; }

        //// Sub Inventory
        //[InverseProperty(nameof(SubInventory.Inventory))]
        //public virtual SubInventory? SubInventory { get; set; }

        //// Account 
        //[InverseProperty(nameof(Account.Inventory))]
        //public virtual Account Account { get; set; } = null!;

        //// Movement
        //[InverseProperty(nameof(Movement.Inventory))]
        //public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();

    }
}
