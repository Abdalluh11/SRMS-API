//using System;
//using System.ComponentModel.DataAnnotations;

//namespace InventoryManagerApi.Models
//{
//    public class Alert
//    {
//        [Key]
//        public int Id { get; set; }
//        [Required]
//        public string Message { get; set; }
//        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
//        [Required]
//        public string Status { get; set; } = "pending"; // "pending" or "read"
//    }
////