//using System;
//using System.ComponentModel.DataAnnotations;

//namespace InventoryManagerApi.Models
//{
//    public class DispensingLog
//    {
//        [Key]
//        public int Id { get; set; }
//        [Required]
//        public int ProductId { get; set; }
//        [Required]
//        public int Quantity { get; set; }
//        [Required]
//        public string Type { get; set; } // "damaged" or "restaurant"
//        public string? Reason { get; set; } // For damaged
//        [Required]
//        public string ManagerId { get; set; } // From JWT claim
//        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
//    }
//}