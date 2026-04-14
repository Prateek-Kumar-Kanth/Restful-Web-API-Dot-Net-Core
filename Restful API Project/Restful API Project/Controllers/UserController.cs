using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restful_API_Project.Models;
using Restful_API_Project.Services;

namespace Restful_API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private UserService _UserService;
        public UserController(UserService User) 
        {
            _UserService = User;
        }
        [HttpPost]
        public IActionResult Index(Users User)
        {
            if (User == null)
            {
                return BadRequest();
            }
            
            bool Result = _UserService.CreateRecord(User);
            if (Result)
                return Ok("New Record Added");
            else
                return BadRequest();

        }
    }
}
