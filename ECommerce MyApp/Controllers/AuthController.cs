
using ECommerce_MyApp.Domain.DTOs;
using ECommerce_MyApp.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_MyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            var result = await _authService.RegisterAsync(model);
            if (result)
            {
                return Ok(new { message = "Registration successful" });
            }

            return BadRequest(new { message = "Email already exists" });
        }

    }
}
