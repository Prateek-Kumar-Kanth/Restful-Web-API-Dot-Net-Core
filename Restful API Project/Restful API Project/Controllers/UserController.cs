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
        [HttpPost]
        public IActionResult Index(Users User)
        {
            if (User == null)
            {
                return BadRequest();
            }
            UserService service = new UserService();
            bool Result = service.CreateRecord(User);
            if (Result)
                return Ok("New Record Added");
            else
                return BadRequest();

        }
    }
}
