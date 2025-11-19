using Microsoft.AspNetCore.Mvc;

namespace ProductHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        [HttpPost("register")]
        public IActionResult UserRegister()
        {

        }
    }
}
