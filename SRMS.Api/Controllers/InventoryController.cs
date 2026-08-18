//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using InventoryManagerApi.Models;
////using InventoryManagerApi.Services;
//using Microsoft.AspNetCore.Authorization;

//namespace InventoryManagerApi.Controllers
//{
//    [ApiController]
//    [Route("api/v1/[controller]")]
//    //[Authorize] // Add if using JWT
//    public class InventoryController : ControllerBase
//    {
//        //private readonly IAlertService _alertService;

//        // In-memory sample data (for testing without DB)
//        private static List<InventoryItem> _inventory = new List<InventoryItem>
//        {
//            new InventoryItem { Id = 1, Name = "Tomatoes", Quantity = 100, LowStockThreshold = 20 },
//            new InventoryItem { Id = 2, Name = "Cheese", Quantity = 50, LowStockThreshold = 10 },
//            new InventoryItem { Id = 3, Name = "Bread", Quantity = 30, LowStockThreshold = 5 },
//            new InventoryItem { Id = 4, Name = "Milk", Quantity = 15, LowStockThreshold = 10 } // Low stock example
//        };

//        private static List<DispensingLog> _dispensingLogs = new List<DispensingLog>
//        {
//            new DispensingLog { Id = 1, ProductId = 1, Quantity = 10, Type = "restaurant", ManagerId = "manager1", Timestamp = System.DateTime.UtcNow.AddDays(-1) },
//            new DispensingLog { Id = 2, ProductId = 2, Quantity = 5, Type = "damaged", Reason = "Expired", ManagerId = "manager1", Timestamp = System.DateTime.UtcNow.AddDays(-2) }
//        };

//        private static List<Alert> _alerts = new List<Alert>
//        {
//            new Alert { Id = 1, Message = "Low stock alert: Milk - Current stock: 15, Threshold: 10.", Timestamp = System.DateTime.UtcNow.AddHours(-1), Status = "pending" },
//            new Alert { Id = 2, Message = "New inventory arrival: Tomatoes - 20 units added. Total stock: 120. Manager: manager1.", Timestamp = System.DateTime.UtcNow.AddHours(-2), Status = "read" },
//            new Alert { Id = 3, Message = "Damaged dispensing: Cheese - 5 units. Reason: Expired. Manager: manager1.", Timestamp = System.DateTime.UtcNow.AddHours(-3), Status = "pending" }
//        };

//        //public InventoryController(IAlertService alertService)
//        //{
//        //    _alertService = alertService;
//        //}

//        // GET: api/inventory
//        [HttpGet]
//        public IActionResult GetInventory()
//        {
//            return Ok(_inventory);
//        }

//        // PUT: api/inventory/{productId}
//        [HttpPut("{productId}")]
//        public async Task<IActionResult> UpdateInventory(int productId, [FromBody] int addedQuantity)
//        {
//            var item = _inventory.FirstOrDefault(i => i.Id == productId);
//            if (item == null) return NotFound();

//            item.Quantity += addedQuantity;

//            // Alert management
//            var managerId = User.Identity.Name ?? "manager1"; // Mock if no auth
//            var message = $"New inventory arrival: {item.Name} - {addedQuantity} units added. Total stock: {item.Quantity}. Manager: {managerId}.";
//            //await _alertService.SendAlertAsync(message);

//            // Add alert to list
//            _alerts.Add(new Alert { Id = _alerts.Max(a => a.Id) + 1, Message = message, Status = "pending" });

//            // Check low stock
//            await CheckLowStockAsync(item);

//            return Ok();
//        }

//        // POST: api/inventory/dispensing
//        [HttpPost("dispensing")]
//        public async Task<IActionResult> RegisterDispensing([FromBody] DispensingRequest request)
//        {
//            var item = _inventory.FirstOrDefault(i => i.Id == request.ProductId);
//            if (item == null) return NotFound();
//            if (request.Quantity > item.Quantity) return BadRequest("Insufficient stock");

//            item.Quantity -= request.Quantity;

//            // Log dispensing
//            var log = new DispensingLog
//            {
//                Id = _dispensingLogs.Max(d => d.Id) + 1,
//                ProductId = request.ProductId,
//                Quantity = request.Quantity,
//                Type = request.Type,
//                Reason = request.Reason,
//                ManagerId = User.Identity.Name ?? "manager1"
//            };
//            _dispensingLogs.Add(log);

//            // Alert management
//            var message = $"{request.Type} dispensing: {item.Name} - {request.Quantity} units. Manager: {log.ManagerId}.";
//            if (request.Type == "damaged") message += $" Reason: {request.Reason}.";
//            //await _alertService.SendAlertAsync(message);

//            // Add alert to list
//            _alerts.Add(new Alert { Id = _alerts.Max(a => a.Id) + 1, Message = message, Status = "pending" });

//            // Check low stock
//            await CheckLowStockAsync(item);

//            return Ok();
//        }

//        // POST: api/inventory/request
//        [HttpPost("request")]
//        public async Task<IActionResult> RequestProduct([FromBody] ProductRequest request)
//        {
//            var item = _inventory.FirstOrDefault(i => i.Id == request.ProductId);
//            if (item == null) return NotFound();

//            // Alert management
//            var message = $"Product request from restaurant: {item.Name} - Requested: {request.RequestedQuantity}, Current stock: {item.Quantity}.";
//            //await _alertService.SendAlertAsync(message);

//            // Add alert to list
//            _alerts.Add(new Alert { Id = _alerts.Max(a => a.Id) + 1, Message = message, Status = "pending" });

//            return Ok();
//        }

//        // GET: api/inventory/alerts
//        [HttpGet("alerts")]
//        public IActionResult GetAlerts()
//        {
//            return Ok(_alerts.OrderByDescending(a => a.Timestamp));
//        }

//        // PUT: api/inventory/alerts/{alertId}
//        [HttpPut("alerts/{alertId}")]
//        public IActionResult MarkAlertAsRead(int alertId)
//        {
//            var alert = _alerts.FirstOrDefault(a => a.Id == alertId);
//            if (alert == null) return NotFound();

//            alert.Status = "read";
//            return Ok();
//        }

//        private async Task CheckLowStockAsync(InventoryItem item)
//        {
//            if (item.Quantity <= item.LowStockThreshold)
//            {
//                var message = $"Low stock alert: {item.Name} - Current stock: {item.Quantity}, Threshold: {item.LowStockThreshold}.";
//                //await _alertService.SendAlertAsync(message);

//                // Add alert to list
//                _alerts.Add(new Alert { Id = _alerts.Max(a => a.Id) + 1, Message = message, Status = "pending" });
//            }
//        }
//    }
//}