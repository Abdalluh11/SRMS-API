//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using SRMS.Data.Entities.ViewModels;
//using SRMS.Infrustructure.Abstracts;

//namespace SRMS.Api.Controllers
//{
    
//    [ApiController]
 
//        public class UsersViewController : ControllerBase
//        {
//            private readonly IUserViewRepository _repository;

//            public UsersViewController(IUserViewRepository repository)
//            {
//                _repository = repository;
//            }

        
//            [HttpGet("/UsersView/GetAllUsers")]
//            public ActionResult<List<vw_UserFullDetails>> GetAll()
//            {
//                return Ok(_repository.GetAllUsersAsync());
//            }

          
//            [HttpGet("/UsersView/{id}")]
//            public ActionResult<vw_UserFullDetails> GetById(int id)
//            {
//                var user = _repository.GetUserByIdAsync(id);
//                if (user == null)
//                    return NotFound(new { message = "المستخدم غير موجود" });

//                return Ok(user);
//            }

        
//        [HttpGet("/role/{roleName}")]
//        public ActionResult<List<vw_UserFullDetails>> GetByRole(string roleName)
//        {
//            return Ok(_repository.GetUsersByRole(roleName));
//        }

     
//        [HttpGet("employees")]
//        public ActionResult<List<vw_UserFullDetails>> GetEmployees()
//        {
//            return Ok(_repository.GetEmployees());
//        }

       
//        [HttpGet("customers")]
//        public ActionResult<List<vw_UserFullDetails>> GetCustomers()
//        {
//            return Ok(_repository.GetCustomers());
//        }
//    }
//}
