using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtpAuthDemo.Entities;
using OtpAuthDemo.Services;

namespace OtpAuthDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var qrBase64 = _authService.GenerateQrCode(request.Email);
            return Ok(new { qrCodeBase64 = qrBase64 });
        }

        [HttpPost("verify")]
        public IActionResult Verify([FromBody] OtpRequest request)
        {
            var isValid = _authService.VerifyCode(request.Email, request.Code);
            if (!isValid) return Unauthorized(new { message = "OTP kodu yanlışdır." });

            return Ok(new { message = "Login uğurludur!" });
        }
    }
}
