using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restful_API_Project.DTO;
using Restful_API_Project.Models;
using Restful_API_Project.Services;

namespace Restful_API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private UserService _UserService;
        public UserController(UserService UserSer) 
        {
            _UserService = UserSer;
        }
        [HttpPost]

        // Dont use Index()this is MVC Styel, Use CreateUser or anything for API style
        public IActionResult CreateUser(UserDto UserDto)
        {

            //User Model object represents database table.
            // here in Action Method we should not accept client request directly in User table instace (not a good practice)
            // that's why we are using one Dto that is nothing but one more class in between.


            // No need to check null in this [ApiController] will handle those thing automatically
            //if (UserDto == null)
            //{
            //    return BadRequest();
            //}

            // Model Validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //Put data from Dto obj to model obj

            Users UsersModel = new Users()
            {
                Id = UserDto.ID,
                Name = UserDto.FullName,
                Email = UserDto.EmailId
            };

            var Result = _UserService.CreateRecord(UsersModel);

            if (!Result)
                return BadRequest("Failed to Create User");

            return Ok(UsersModel);
            
                

        }
    }
}
