using System.ComponentModel.DataAnnotations;

namespace InventoryManagerApi.Models
{
    public class ProductRequest
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int RequestedQuantity { get; set; }
    }
}