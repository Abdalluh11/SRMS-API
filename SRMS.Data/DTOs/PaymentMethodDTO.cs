using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SRMS.Data.DTOs
{
    public class PaymentMethodDto
    {
        public int? PaymentMethodId { get; set; }
        public string? Name { get; set; }
        public IFormFile? Image { get; set; }
       
    }
}