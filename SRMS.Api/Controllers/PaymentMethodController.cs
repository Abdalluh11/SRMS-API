using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Data.DTOs;
using SRMS.Core.Features.PaymentMethodCore.Commands.Models;
using SRMS.Core.Features.PaymentMethodCore.Queries.Models;
using SRMS.Api.HelperController;


namespace SRMS.Api.Controllers
{
    [ApiController]

    public class PaymentMethodsController(IImageClass imageClass) : AppControllerBase
    {
        private readonly IImageClass _imageClass= imageClass;

        [HttpGet("/PaymentMethod/GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetPaymentMethodsQuery());
            return NewResult(result);
        }

        [HttpPost("/PaymentMethod/Add")]
        public async Task<IActionResult> Create([FromForm] PaymentMethodDto model)
        {
            if (model.Image == null || model.Image.Length == 0)
            {
                return BadRequest(new { message = "الصورة مطلوبة" });
            }

            // التحقق من نوع الملف
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".svg" };
            var fileExtension = Path.GetExtension(model.Image.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest(new { message = "نوع الملف غير مسموح به" });
            }

            // رفع الصورة وتخزينها
            var imagePath = await _imageClass.SaveImageAsync(model.Image, "PaymentMethod");

            // إرسال البيانات إلى Command Handler
            var command = new AddPaymentMethodCommand
            {
                Name = model.Name ?? string.Empty,
                ImageUrl = imagePath
            };

            var result = await Mediator.Send(command);

            return NewResult(result);
        }

          }
}
