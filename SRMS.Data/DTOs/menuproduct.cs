using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int KitchenDepartmentId { get; set; }
    }

    public class ProductSizeDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int QuantityInUnit { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class ProductMenuOrderDto
    {
        public int ProductId { get; set; }
        public int ProductSizeId { get; set; }
        public int Quantity { get; set; }
        public ProductDto Product { get; set; } = null!;
        public ProductSizeDto ProductSize { get; set; } = null!;
    }


    public class InvoiceDto
    {
        public int Id { get; set; } 
        public ProductMenuOrderDto[] Items { get; set; } = [];
        public string Status { get; set; } = string.Empty;
        // "pending", "suspended", "completed"
        public string? PaymentMethod { get; set; } // "cash", "electronic"
        public decimal Total { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string? Type { get; set; } // "local", "takeaway", "online"
        public DateTime? Timestamp { get; set; } = DateTime.UtcNow;
        public int? TableNumber { get; set; }
        public string? Address { get; set; }
    }

    public enum InvoiceStatus
    {
        Pending,       // قيد الانتظار
        InProgress,    // جاري التحضير
        Completed,     // تم الإعداد
        Cancelled      // ملغى
    }

    // DTO لتحديث حالة الطلب
    public class UpdateInvoiceStatusDto
    {
        public int InvoiceId { get; set; }
        public InvoiceStatus NewStatus { get; set; }
    }

}


