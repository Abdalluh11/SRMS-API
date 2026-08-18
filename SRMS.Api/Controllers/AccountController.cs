//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SRMS.Api.Base;
//using SRMS.Data.AppMetaData;

//namespace SRMS.Api.Controllers
//{

//    [ApiController]
//    public class AccountController : AppControllerBase
//    {

//        [HttpGet(Router.AccountRouting.List)]

//        public async Task<IActionResult> GetAccountList()
//        {
//            var response = await Mediator.Send(new GetAccountListQuery());
//            return Ok(response);
//        }

//        // http://ddddd/2 
//        // route
//        [HttpGet(Router.AccountRouting.GetById)]
//        public async Task<IActionResult> GetAccountById([FromRoute] int id)
//        {
//            //  var response = await _medidator.Send(new GetAccountByIdQuery() {Id=id});
//            return NewResult(await Mediator.Send(new GetAccountByIdQuery(id)));

//        }

//        [Authorize(Policy = "CreateAccount")]
//        [HttpPost(Router.AccountRouting.Create)]
//        public async Task<IActionResult> Create([FromBody] AddAccountCommand command)
//        {
//            return NewResult(await Mediator.Send(command));

//        }

//        [Authorize(Policy = "EditAccount")]
//        [HttpPut(Router.AccountRouting.Edit)]
//        public async Task<IActionResult> Edit([FromBody] EditAccountCommand command)
//        {
//            //  var response = await _medidator.Send(new EditAccountCommand() {Id=id});
//            return NewResult(await Mediator.Send(command));

//        }

//        [Authorize(Policy = "DeleteAccount")]
//        [HttpPut(Router.AccountRouting.Delete)]
//        public async Task<IActionResult> Delete([FromRoute] int id)
//        {
//            return NewResult(await Mediator.Send(new DeleteAccountCommand(id)));
//        }
//    }

//}
