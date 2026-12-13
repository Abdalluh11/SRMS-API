//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.CodeAnalysis.CSharp.Syntax;
//using SRMS.Api.AppHub;
//using SRMS.Api.Base;
//using SRMS.Core.Features.KitchenDepartmetnCore.Queries.Modlels;

////using SRMS.Api.Controllers.Models;
//using SRMS.Core.Features.UnitMeasure.Commands.Models;
//using SRMS.Core.Features.UnitMeasure.Quaries.Models;
//using SRMS.Data.DTOs;
//using SRMS.Data.Entities;
//using SRMS.Infructructure.Abstracts;

//namespace SRMS.Api.Controllers
//{

//    [ApiController]
//    public class MenuOrderController : AppControllerBase
//    {


//        private readonly IHubContext<KitchenHub> _hubContext;


//        public MenuOrderController(IHubContext<KitchenHub> hubContext)
//        {
//            _hubContext = hubContext;
//        }
//        private IOrderMenuRepository _orderMenuRepository;
//        public MenuOrderController(IOrderMenuRepository orderMenuRepository)
//        {
//            _orderMenuRepository = orderMenuRepository;
//        }

//        [HttpPost("Api/v1/MenuOrder/Create")]
//        public async Task<IActionResult> Create([FromBody] AddMenuOrder command)
//        {
//            var order = new OrderMenu();
            
//            var response = await _orderMenuRepository.AddAsync();
//            return NewResult(response);
//        }

//        /// <summary>
//        /// Get Unit Of Measure with Pagination
//        /// </summary>
//        /// 
//        [HttpGet("Api/v1/UnitMeasure/pagination")]
//        public async Task<IActionResult> GetUnitOfMeasurePagination(
//            [FromQuery] GetUnitOfMeasurePaginationQuery query)
//        {
//            var result = await Mediator.Send(query);
//            return Ok(result);
//        }

//        /// <summary>
//        /// Get Unit Of Measure By Id
//        /// </summary>
//        [HttpGet("Api/v1/UnitMeasure/GetUOM/{id}")]
//        public async Task<IActionResult> GetUnitOfMeasureById([FromRoute] int id)
//        {
//            var query = new GetDepartmentEmployeeByIdQuery(id);
//            var result = await Mediator.Send(query);

//            return NewResult(result);
//        }




//        [HttpPost("/MenuOrder/CreateOrder")]
//        public async Task<IActionResult> CreateInvoice([FromBody] InvoiceDto invoice)
//        {


//            var Invoiceme = invoice;
//            if (invoice.Items == null || invoice.Items.Length == 0)
//            {
//                return BadRequest(new { message = "لا توجد أصناف في الفاتورة" });
//            }





//            var savedId = await _invoiceService.SaveAsync(invoice);

//            var ordersByDepartment = invoice.Items
//                .Where(x => x.Product != null)
//                .GroupBy(x => x.Product?.KitchenDepartmentId)
//                .ToList();

          
//            foreach (var group in ordersByDepartment)
//            {
//                var departmentId = group.Key;
//                var departmentItems = group.ToList();



//                await _hubContext.Clients
//                    .Group($"department-{departmentId}")
//                    .SendAsync("ReceiveNewOrder", $"youtdepartment is{departmentId}");
//            }

//            return Ok(new { message = "تم استلام الفاتورة وإرسالها للأقسام", invoiceId = 101 });
//        }


     
//        [HttpGet("/MenuOrder/GetAllKitchenDeptName")]
//        public async Task<IActionResult> GetAllKitchenDeptName()
//        {
//            var query = new GetKitchenDepartmentNameQueries();
//            var result = await Mediator.Send(query);

//            return NewResult(result);
//        }




//    }
//}


using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.OrderMenuCore.Commands.Models;
using SRMS.Core.Features.KitchenDepartmetnCore.Queries.Modlels;

namespace SRMS.Api.Controllers;

[ApiController]
[Authorize]
public sealed class MenuOrderController : AppControllerBase
{
    [HttpGet("/MenuOrder/GetAllKitchenDeptName")]
    public async Task<IActionResult> GetAllKitchenDeptName(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetKitchenDepartmentNameQueries(), cancellationToken);
        return NewResult(result);
    }

    [HttpPost("/MenuOrder/SimulatePayment")]
    public async Task<IActionResult> SimulatePayment([FromBody] SimulateMenuOrderPaymentCommand command)
    {
        command.CurrentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;

        var result = await Mediator.Send(command);
        return NewResult(result);
    }
}
