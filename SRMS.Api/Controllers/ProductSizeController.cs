using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using SRMS.Api.Base;
using SRMS.Core.Features.ProductCore.Queries.Models;
using SRMS.Core.Features.ProductSizeCore.Commands.Models;
using SRMS.Core.Features.ProductSizeCore.Queries.Models;
using SRMS.Data.Entities;
using SRMS.Data.Results;
using SRMS.Infrustructure.Context;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public class ProductSizeController : AppControllerBase
    {
        private readonly SRMSDbContext _context;

        public ProductSizeController(SRMSDbContext context)
        {
            _context = context;
        }

        [HttpPost("/ProductSize/Create")]
        public async Task<IActionResult> Create([FromBody] AddProductSizeCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        // GET: /productsizes/5
        [HttpGet("/productsizes/${productId}")]
        public async Task<IActionResult> GetProductSizes([FromRoute] int productId)
        {
          
            var query = new GetProductSizeByProductIdQuery(productId);
            var result = await Mediator.Send(query);

            return Ok(result);
        }
    }
}
