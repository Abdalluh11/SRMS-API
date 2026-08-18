using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.Authentication.Commands.Models;
using SRMS.Core.Features.Authentication.Queries.Models;
using SRMS.Data.AppMetaData;
using SRMS.Data.DTOs;
using SRMS.Data.Helpers;

namespace SRMS.Api.Controllers
{

    [ApiController]

    public class AuthenticationController : AppControllerBase
    {



        //public async Task<ActionResult> Login([FromBody] SignInCommand request)
        //{
        //    try
        //    {
        //        var command = new SignInCommand
        //        {
        //            username = request.username,
        //            password = request.password
        //        };

        //        var result = await Mediator.Send(command);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }


        //}


        [HttpPost(Router.Authentication.SignIn)]
       


        public async Task<IActionResult> Create([FromBody] SignInCommand command)
        {
            
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        //[HttpPost(Router.Authentication.RefreshToken)]
        //public async Task<IActionResult> RefreshToken([FromForm] RefreshTokenCommand command)
        //{
        //    var response = await Mediator.Send(command);
        //    return NewResult(response);
        //}

        //[HttpPost(Router.Authentication.Logout)]

        //public async Task<IActionResult> Logout()
        //{
        //    return Ok("hello");
        //}

        //[HttpGet(Router.Authentication.ValidateToken)]
        //public async Task<IActionResult> ValidateToken([FromQuery] AuthorizeUserQuery query)
        //{
        //    var response = await Mediator.Send(query);
        //    return NewResult(response);
        //}

        //[HttpGet(Router.Authentication.ConfirmEmail)]
        //public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailQuery query)
        //{
        //    var response = await Mediator.Send(query);
        //    return NewResult(response);
        //}

        //[HttpPost(Router.Authentication.SendResetPasswordCode)]
        //public async Task<IActionResult> SendResetPassword([FromQuery] SendResetPasswordCommand command)
        //{
        //    var response = await Mediator.Send(command);
        //    return NewResult(response);
        //}

        //[HttpGet(Router.Authentication.ConfirmResetPasswordCode)]
        //public async Task<IActionResult> ConfirmResetPassword([FromQuery] ConfirmResetPasswordQuery query)
        //{
        //    var response = await Mediator.Send(query);
        //    return NewResult(response);
        //}

        //[HttpPost(Router.Authentication.ResetPassword)]
        //public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordCommand command)
        //{
        //    var response = await Mediator.Send(command);
        //    return NewResult(response);
        //}

        //[HttpPost("register")]
        //[AllowAnonymous]
        //public async Task<ActionResult<bool>> Register([FromBody] RegisterRequest request)
        //{
        //    try
        //    {
        //        var command = new RegisterCommand
        //        {
        //            Username = request.Username,
        //            Email = request.Email,
        //            FirstName = request.FirstName,
        //            LastName = request.LastName,
        //            Password = request.Password
        //        };

        //        var result = await _mediator.Send(command);
        //        return Ok(new { success = result, message = "User registered successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }

        //    return Ok(new { success = result, message = "User registered successfully" });
        //}

        //[HttpPost("change-password")]
        //[Authorize]
        //public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        //{
        //    try
        //    {
        //        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        //        if (string.IsNullOrEmpty(userId))
        //            return Unauthorized();

        //        var authService = HttpContext.RequestServices.GetRequiredService<IAuthService>();
        //        var result = await authService.ChangePasswordAsync(userId, request);

        //        return Ok(new { success = result, message = "Password changed successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        //[HttpGet("current-user")]
        //[Authorize]


        //public async Task<ActionResult<UserDto>> GetCurrentUser()
        //{
        //    try
        //    {
        //        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        //        if (string.IsNullOrEmpty(userId))
        //            return Unauthorized();

        //        var authService = HttpContext.RequestServices.GetRequiredService<IAuthService>();
        //        var result = await authService.GetCurrentUserAsync(userId);

        //        if (result == null)
        //            return NotFound();

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

    }
}
