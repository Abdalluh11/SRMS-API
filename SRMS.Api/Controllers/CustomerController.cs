using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRMS.Api.Base;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Context;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    [Authorize]
    public class CustomerController : AppControllerBase
    {
        private readonly SRMSDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        public CustomerController(SRMSDbContext dbContext, UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet("/Customer")]
        public async Task<IActionResult> GetAllCustomers(CancellationToken cancellationToken)
        {
            var customers = await (
                from customer in _dbContext.Customers.AsNoTracking()
                join party in _dbContext.Parties.AsNoTracking() on customer.Id equals party.Id
                join user in _userManager.Users.AsNoTracking() on customer.Id equals user.Id
                where party.PartyType == "Customer"
                select new CustomerResponse
                {
                    Id = customer.Id,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    IsActive = user.IsActive ?? true,
                    FirstName = party.FirstName,
                    MiddleName = party.MiddleName,
                    LastName = party.LastName,
                    Phone = _dbContext.PartiesPhones.AsNoTracking().Where(phone => phone.PartyId == party.Id)
                        .OrderBy(phone => phone.Id).Select(phone => phone.Phone).FirstOrDefault(),
                    City = _dbContext.PartiesAddresses.AsNoTracking().Where(address => address.PartyId == party.Id)
                        .OrderBy(address => address.Id).Select(address => address.City).FirstOrDefault(),
                    Street = _dbContext.PartiesAddresses.AsNoTracking().Where(address => address.PartyId == party.Id)
                        .OrderBy(address => address.Id).Select(address => address.Street).FirstOrDefault(),
                    ApartmentNumber = _dbContext.PartiesAddresses.AsNoTracking().Where(address => address.PartyId == party.Id)
                        .OrderBy(address => address.Id).Select(address => address.ApartmentNumber).FirstOrDefault(),
                    RoleId = user.RoleId
                })
                .OrderBy(customer => customer.FirstName)
                .ThenBy(customer => customer.LastName)
                .ToListAsync(cancellationToken);

            var roles = await _roleManager.Roles.AsNoTracking()
                .ToDictionaryAsync(role => role.Id, role => role.Name, cancellationToken);
            foreach (var customer in customers)
            {
                if (customer.RoleId.HasValue && roles.TryGetValue(customer.RoleId.Value, out var roleName))
                    customer.RoleName = roleName;
                customer.RoleId = null;
            }

            return Ok(new { succeeded = true, data = customers });
        }

        [HttpGet("/Customer/Role")]
        public async Task<IActionResult> GetCustomerRole()
        {
            var role = await _roleManager.FindByNameAsync("Customer");
            if (role == null)
                return NotFound(new { succeeded = false, message = "دور Customer غير موجود. أضف الدور قبل إنشاء العملاء." });

            return Ok(new { succeeded = true, data = new { role.Id, role.Name } });
        }

        [HttpPost("/Customer")]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var role = await _roleManager.FindByNameAsync("Customer");
            if (role == null)
                return NotFound(new { succeeded = false, message = "دور Customer غير موجود. أضف الدور قبل إنشاء العملاء." });

            var result = await Mediator.Send(new AddUserCommand
            {
                UserName = request.UserName.Trim(),
                Email = request.Email.Trim(),
                Password = request.Password,
                ConfirmPassword = request.Password,
                UserType = "Party",
                PartyTypePos = "Customer",
                roleId = role.Id,
                FirstName = request.FirstName.Trim(),
                MiddleName = request.MiddleName?.Trim() ?? string.Empty,
                LastName = request.LastName.Trim(),
                Phone = request.Phone?.Trim(),
                City = request.City?.Trim(),
                Street = request.Street?.Trim(),
                ApartmentNumber = request.ApartmentNumber?.Trim()
            });

            return NewResult(result);
        }

        [HttpPut("/Customer/{id:int}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] UpdateCustomerRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (!await _dbContext.Customers.AnyAsync(customer => customer.Id == id, cancellationToken))
                return NotFound(new { succeeded = false, message = "العميل غير موجود." });

            var user = await _userManager.FindByIdAsync(id.ToString());
            var party = await _dbContext.Parties.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (user == null || party == null || party.PartyType != "Customer")
                return NotFound(new { succeeded = false, message = "تعذر العثور على حساب العميل أو بياناته المرتبطة." });

            var normalizedUserName = _userManager.NormalizeName(request.UserName.Trim());
            if (await _userManager.Users.AnyAsync(item => item.Id != id && item.NormalizedUserName == normalizedUserName, cancellationToken))
                return BadRequest(new { succeeded = false, message = "اسم المستخدم مستخدم مسبقًا." });

            var normalizedEmail = _userManager.NormalizeEmail(request.Email.Trim());
            if (await _userManager.Users.AnyAsync(item => item.Id != id && item.NormalizedEmail == normalizedEmail, cancellationToken))
                return BadRequest(new { succeeded = false, message = "البريد الإلكتروني مستخدم مسبقًا." });

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            user.UserName = request.UserName.Trim();
            user.NormalizedUserName = normalizedUserName;
            user.Email = request.Email.Trim();
            user.NormalizedEmail = normalizedEmail;
            user.PhoneNumber = request.Phone?.Trim();
            party.FirstName = request.FirstName.Trim();
            party.MiddleName = request.MiddleName?.Trim() ?? string.Empty;
            party.LastName = request.LastName.Trim();

            var phone = await _dbContext.PartiesPhones.Where(item => item.PartyId == id).OrderBy(item => item.Id).FirstOrDefaultAsync(cancellationToken);
            if (phone == null)
                _dbContext.PartiesPhones.Add(new PartiesPhone { PartyId = id, Phone = request.Phone?.Trim() ?? string.Empty });
            else
                phone.Phone = request.Phone?.Trim() ?? string.Empty;

            var address = await _dbContext.PartiesAddresses.Where(item => item.PartyId == id).OrderBy(item => item.Id).FirstOrDefaultAsync(cancellationToken);
            if (address == null)
            {
                address = new PartiesAddress { PartyId = id };
                _dbContext.PartiesAddresses.Add(address);
            }
            address.City = request.City?.Trim() ?? string.Empty;
            address.Street = request.Street?.Trim() ?? string.Empty;
            address.ApartmentNumber = request.ApartmentNumber?.Trim() ?? string.Empty;

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return BadRequest(new { succeeded = false, message = string.Join(" ", identityResult.Errors.Select(error => error.Description)) });
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new { succeeded = true, message = "تم تحديث بيانات العميل." });
        }

        [HttpPatch("/Customer/{id:int}/status")]
        public async Task<IActionResult> SetCustomerStatus(int id, [FromBody] SetCustomerStatusRequest request, CancellationToken cancellationToken)
        {
            if (!await _dbContext.Customers.AnyAsync(customer => customer.Id == id, cancellationToken))
                return NotFound(new { succeeded = false, message = "العميل غير موجود." });

            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound(new { succeeded = false, message = "حساب العميل غير موجود." });

            user.IsActive = request.IsActive;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(new { succeeded = false, message = string.Join(" ", result.Errors.Select(error => error.Description)) });

            return Ok(new { succeeded = true, message = request.IsActive ? "تم تفعيل حساب العميل." : "تم إيقاف حساب العميل." });
        }
    }

    public sealed class CustomerResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? ApartmentNumber { get; set; }
        public string? RoleName { get; set; }
        public int? RoleId { get; set; }
    }

    public sealed class CreateCustomerRequest
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100)]
        public string UserName { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MinLength(8)]
        public string Password { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? ApartmentNumber { get; set; }
    }

    public sealed class UpdateCustomerRequest
    {
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100)]
        public string UserName { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? ApartmentNumber { get; set; }
    }

    public sealed class SetCustomerStatusRequest
    {
        public bool IsActive { get; set; }
    }
}
