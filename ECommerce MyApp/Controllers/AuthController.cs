using ECommerce_MyApp.Application.Response;
using ECommerce_MyApp.Domain.DTOs;
using ECommerce_MyApp.Infrastructure;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace ECommerce_MyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, IConfiguration configuration) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IConfiguration _configuration = configuration;


        #region register api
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
        #endregion

        #region login api
        [HttpGet("login")]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            var result = _authService.LoginAsync(model); 

            if (result == "USER_NOT_FOUND")
            {
                return NotFound(new APIResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = "User not found. Please register first."
                });
            }

            if (result == "INVALID_PASSWORD")
            {
                return Unauthorized(new APIResponse
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Success = false,
                    Message = "Invalid password. Please try again."
                });
            }

            // Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();

            HttpContext.Session.SetString("OTP_" + model.Email, otp);
            HttpContext.Session.SetString("UserEmail", model.Email);

            await SendOTPEmail(model.Email, otp);

            return Ok(new APIResponse
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "OTP sent successfully",
                Data = new
                {
                    Email = model.Email
                }
            });
        }
        private async Task SendOTPEmail(string toEmail, string otp)
        {
            var senderEmail = _configuration["EmailSettings:UserName"];
            var appPassword = _configuration["EmailSettings:Password"];
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("MyApp", "your_email@gmail.com"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Your OTP Code";

            //message.Body = new TextPart("plain")
            //{
            //    Text = $"Your OTP code is: {otp}"
            //};

            message.Body = new TextPart("html")
            {
                Text = $@"
                                            <p>Dear User,</p>
                                            <p><strong>Your OTP code is: <span style='font-size:18px;color:#d9534f;'>{otp}</span></strong></p>
                                            <p>Please use this code to complete your verification.</p>
                                            <br>
                                            <p>Thank you,<br>MyApp Team</p>"
            };

            using (var client = new SmtpClient())
            {
                try
                {
                    // Server Certificate false
                    //client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(senderEmail, appPassword);
                    await client.SendAsync(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error sending OTP email: " + ex.Message);
                    throw;
                }
                finally
                {
                    await client.DisconnectAsync(true);
                }
            }
        }
        #endregion

    }
}
