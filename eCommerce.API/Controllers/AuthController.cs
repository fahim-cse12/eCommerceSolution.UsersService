using eCommerce.Core.Dto;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
             _userService  = userService;  
        }

        [HttpPost("register")]
        public async Task<IActionResult>  Register(RegisterRequest registerRequest)
        {
            if (registerRequest == null) 
            {
                return BadRequest("Invalid Registration Data ");
            }
            var result = await _userService.Register(registerRequest);
            if (result == null || !result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            if (loginRequest == null)
            {
                return BadRequest("Invalid login data");
            }
            var response = await _userService.Login(loginRequest);
            if (response == null || !response.Success)
                return Unauthorized(response);
            return Ok(response);
        }
    }
}
