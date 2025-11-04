using CuttingPortalApi.Models;
using CuttingPortalApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CuttingPortalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _authService.LoginAsync(loginRequest);

            if (user == null)
            {
           
                return Unauthorized(new { Message = "Invalid username or password" });
            }

          
            return Ok(new { Message = "Login successful", Username = user.Name });
        }
    
}
}
