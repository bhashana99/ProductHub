using Microsoft.AspNetCore.Mvc;
using ProductHub.Api.DTOs;
using ProductHub.Api.Repositories;

namespace ProductHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly AuthRepo _authRepo;

        public AuthController(AuthRepo authRepo)
        {
            _authRepo = authRepo;
        }

        [HttpPost("register")]
        public IActionResult UserRegister(UserRequestDTO userRequestDTO)
        {
            if(userRequestDTO == null)
            {
                return BadRequest("User Details is Null");
            }

            UserResponseDto response  = _authRepo.userRegister(userRequestDTO);

            return StatusCode(201, response);
        }
    }
}
