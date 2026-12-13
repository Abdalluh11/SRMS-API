using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using Microsoft.AspNetCore.Identity;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Features.KitchenCore.Queries.Models;
using SRMS.Core.Features.SupplierCore.Queries.Models;
using SRMS.Data.Entities.Identity;

namespace SRMS.Api.Controllers
{
 
    [ApiController]
    public class SupplierController : AppControllerBase
    {
        private readonly RoleManager<Role> _roleManager;

        public SupplierController(RoleManager<Role> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet("/Supplier")]
        public async Task<IActionResult> GetAllSupplier()
        {
            var query = new GetAllSupplierQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }

        [HttpPost("/Supplier")]
        public async Task<IActionResult> Create([FromBody] AddUserCommand command)
        {
            command.UserType = "Party";
            command.PartyTypePos = "Supplier";
            if (command.roleId == 0)
            {
                var role = await _roleManager.FindByNameAsync("Supplier");
                if (role == null) return BadRequest("Supplier role was not found.");
                command.roleId = role.Id;
            }
            return NewResult(await Mediator.Send(command));
        }

        [HttpPut("/Supplier/{id:int}")]
        public async Task<IActionResult> Edit(int id, [FromBody] EditUserCommand command)
        {
            command.Id = id;
            return NewResult(await Mediator.Send(command));
        }

        [HttpDelete("/Supplier/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return NewResult(await Mediator.Send(new DeleteUserCommand(id)));
        }
    }
}
