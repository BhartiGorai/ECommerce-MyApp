using ECommerce_MyApp.Application.Response;
using ECommerce_MyApp.Domain.DTOs;
using ECommerce_MyApp.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_MyApp.Controllers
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

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            var response = new APIResponse();

            try
            {
                bool result = await _authService.RegisterAsync(model);

                if (result)
                {
                    response.StatusCode = StatusCodes.Status200OK;
                    response.Success = true;
                    response.Message = "Registration successful";
                    response.Data = null;

                    return Ok(response);
                }

                response.StatusCode = StatusCodes.Status400BadRequest;
                response.Success = false;
                response.Message = "Email already exists";
                response.Data = null;

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Success = false;
                response.Message = "Registration failed";
                response.Data = ex.Message; 

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

    }
}
