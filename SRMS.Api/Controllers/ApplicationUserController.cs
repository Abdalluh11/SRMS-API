using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Features.ApplicationUser.Queries.Models;
using SRMS.Data.AppMetaData;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public class ApplicationUserController : AppControllerBase
    {
       
        //  Create User 
        //
        [HttpPost(Router.ApplicationUserRouting.Create)]
        public async Task<IActionResult> Create([FromBody] AddUserCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        // Get User Pagination Query 

        [HttpGet(Router.ApplicationUserRouting.Paginated)]
        public async Task<IActionResult> Paginated([FromQuery] GetUserPaginationQuery query)
        {
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        //   Get User By Id

        [HttpGet(Router.ApplicationUserRouting.GetByID)]
        public async Task<IActionResult> GetUserByID([FromRoute] int id)
        {
            return NewResult(await Mediator.Send(new GetUserByIdQuery(id)));
        }

        //  Edit User

        [HttpPut(Router.ApplicationUserRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditUserCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        // Delete User

        [HttpDelete(Router.ApplicationUserRouting.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            return NewResult(await Mediator.Send(new DeleteUserCommand(id)));
        }

     
        [HttpGet(Router.ApplicationUserRouting.GetAll)]
        public async Task<IActionResult> GetAllUser()
        {
            var query = new GetAllUserQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }

        // Change Password

        [HttpPut(Router.ApplicationUserRouting.ChangePassword)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangeUserPasswordCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }


       


    }
}
