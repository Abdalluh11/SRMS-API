using Microsoft.AspNetCore.Http;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class BankDto
    {
        // bank attribute
        public int? BankId { get; set; }
        public string? SecretKey { get; set; } 
        public decimal? Balance { get; set; }
        public string? AccountNumberBank { get; set; } = string.Empty;
        public int? PaymentMethodId { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        
    }

    public class BankFormDto
    {

        public string? BankId { get; set; }
        public string? SecretKey { get; set; }
        public string? Balance { get; set; }
        public string? AccountNumberBank { get; set; } = string.Empty;
        public string? PaymentMethodId { get; set; }
        public string? Name { get; set; }
        public IFormFile? Image { get; set; }
    }

      
    }
