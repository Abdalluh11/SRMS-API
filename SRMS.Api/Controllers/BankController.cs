using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Api.HelperController;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Core.Features.BankCore.Commands.Models;
using SRMS.Core.Features.BankCore.Queries.Models;
using SRMS.Core.Features.PaymentMethodCore.Commands.Models;
using SRMS.Data.AppMetaData;
using SRMS.Data.DTOs;
using SRMS.Data.Enums;
using SRMS.Service.Abstracts;

namespace SRMS.Api.Controllers
{

    [ApiController]
    public class BankController(IImageClass imageClass) : AppControllerBase
    {
        private readonly IImageClass _imageClass = imageClass;

        [HttpPost(Router.BanksRoute.Create)]
        //[HasPermission(Permissions.DEPT_EMP_CREATE)]
        public async Task<IActionResult> Create([FromForm] BankFormDto model)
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
            var imagePath = await _imageClass.SaveImageAsync(model.Image, "BankImage");

            // إرسال البيانات إلى Command Handler
            var command = new AddBankCommand
            { 
                SecretKey = model.SecretKey,
                Balance = decimal.Parse(model.Balance!),
                Image = imagePath,
                Name = model.Name ?? string.Empty,
               
            };

            var result = await Mediator.Send(command);

            return NewResult(result);
          

        }

        [HttpPost(Router.BanksRoute.Edit)]
        //[HasPermission(Permissions.DEPT_EMP_EDIT)]
        public async Task<IActionResult> Edit([FromForm] BankFormDto model)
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
            var imagePath = await _imageClass.SaveImageAsync(model.Image, "BankImage");

            // إرسال البيانات إلى Command Handler
            var command = new EditBankCommand
            {
                BankId = int.Parse(model.BankId!),
                SecretKey = model.SecretKey,
                Balance = decimal.Parse(model.Balance!),
                AccountNumberBank = model.AccountNumberBank,
                PaymentMethodId = int.Parse(model.PaymentMethodId!),
                Image = imagePath,
                Name = model.Name ?? string.Empty,

            };

            var result = await Mediator.Send(command);

            return NewResult(result);
        }

        //[SwaggerOperation(Summary = "حذف قسم الموظفين ", OperationId = "DeleteDepartmentEmployeeId")]
        [HttpDelete(Router.BanksRoute.Delete)]
        //[HasPermission(Permissions.DEPT_EMP_DELETE)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await Mediator.Send(new DeleteBankCommand(id));
            return NewResult(response);
        }



        [HttpGet(Router.BanksRoute.Pagination)]
        //[HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetBankPagination(
            [FromQuery] GetBankPaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet(Router.BanksRoute.GetBankById)]
        //[HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetBankById([FromRoute] int id)
        {
            var query = new GetBankByIdQuery(id);
            var result = await Mediator.Send(query);
            return NewResult(result);
        }

        [HttpGet(Router.BanksRoute.AllBanks)]
        //[HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetAllBanks()
        {
            var query = new GetAllBankQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }

    }
}
