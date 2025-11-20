using Microsoft.AspNetCore.Mvc;
using ProductHub.Api.DTOs;
using ProductHub.Api.Models;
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

            UserResponseDto response  = _authRepo.UserRegister(userRequestDTO);

            return StatusCode(201, response);
        }


        [HttpPost("login")]
        public IActionResult UserLogin(UserRequestDTO dTO)
        {
            if(dTO == null)
            {
                return BadRequest(new { Message = "Username or password is incorrect" });
            }

            UserResponseDto response = _authRepo.UserLogin(dTO.Username,dTO.Password);

            if (response == null)
            {
                return BadRequest(new { Message = "Username or password is incorrect" });
            }

            var token = _authRepo.GenerateJwtToken(response);

           

            return Ok(
                new
                {
                    Message = "Loging Successful",
                    User = response,
                    Token = token
                });
        }
    }



}
