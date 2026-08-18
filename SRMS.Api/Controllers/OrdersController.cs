//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.SignalR;
//using SRMS.Api.AppHub;
//using SRMS.Data.DTOs;
//using System.Collections.Concurrent;


//namespace SRMS.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class OrdersController : ControllerBase
//    {


//            private readonly IHubContext<KitchenHub> _hubContext;

     
//            public OrdersController(IHubContext<KitchenHub> hubContext)
//            {
//                _hubContext = hubContext;
//            }

       
//            [HttpPost]
//            public async Task<IActionResult> CreateInvoice([FromBody] InvoiceDto invoice)
//            {
//                if (invoice.Items == null || invoice.Items.Length == 0)
//                    return BadRequest("لا توجد أصناف");
            
             
//                invoice.Id = _invoices.Count + 1;
//                invoice.Status = "Pending";
//                invoice.Timestamp = DateTime.Now;
                
                
               
//                await SendToKitchen(invoice);

//                return Ok(new { message = "تم استلام الفاتورة", invoiceId = invoice.Id });
//            }

     
//        [HttpPut("status")]
//        public async Task<IActionResult> UpdateStatus([FromBody] UpdateInvoiceStatusDto request)
//        {
//            if (!_invoices.ContainsKey(request.InvoiceId))
//                return NotFound("الفاتورة غير موجودة");

//            var invoice = _invoices[request.InvoiceId];
//            invoice.Status = ;
//            _invoices[request.InvoiceId] = invoice;

      
//            await _hubContext.Clients.All.SendAsync("InvoiceStatusChanged", new
//            {
//                invoiceId = invoice.Id,
//                status = invoice.Status.ToString(),
//                tableNumber = invoice.TableNumber,
//                type = invoice.Type
//            });

//            return Ok(new { message = "تم تحديث الحالة", status = invoice.Status });
//        }

//        [HttpGet]
//            public IActionResult GetAllInvoices()
//            {
//                return Ok(_invoices.Values.OrderByDescending(x => x.Timestamp));
//            }

      
//            private async Task SendToKitchen(InvoiceDto invoice)
//            {
//                var ordersByDepartment = invoice.Items
//                    .Where(x => x.Product != null)
//                    .GroupBy(x => x.Product.KitchenDepartmentId)
//                    .ToList();

//                foreach (var group in ordersByDepartment)
//                {
//                    var notification = new
//                    {
//                        invoiceId = invoice.Id,
//                        invoice.Type,
//                        invoice.TableNumber,
//                        invoice.Address,
//                        invoice.PaymentMethod,
//                        Items = group.ToList(),
//                        Status = invoice.Status.ToString(),
//                        Timestamp = DateTime.Now
//                    };

//                    await _hubContext.Clients
//                        .Group($"department-{group.Key}")
//                        .SendAsync("ReceiveNewOrder", notification);
//                }
//            }
//        }
//    }
