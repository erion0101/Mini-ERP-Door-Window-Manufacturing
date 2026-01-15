using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Commands.Command;
using Application.Services.IService;

namespace Mini_ERP___Door___Window_Manufacturing_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IJwtService _jwtService;

        public AuthController(IMediator mediator, IJwtService jwtService)
        {
            _mediator = mediator;
            _jwtService = jwtService;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> RegisterEmployee(RegisterEmployeCommand dto, CancellationToken token)
        {
            var command = new RegisterEmployeCommand
            (
                FirstName: dto.FirstName,
                LastName: dto.LastName,
                Email: dto.Email,
                Password: dto.Password,
                Address: dto.Address,
                Salary: dto.Salary,
                PhoneNumber: dto.PhoneNumber,
                RoleId: dto.RoleId
            );

            var result = await _mediator.Send(command, token);
            if (!result.IsSuccess) return BadRequest(result.Error);

            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Login(LoginCommand dto, CancellationToken token)
        {
            var command = new LoginCommand(Email: dto.Email, Password: dto.Password);
            var result = await _mediator.Send(command, token);

            if (!result.Success)
                return BadRequest(result.Message);

            // Set refresh token in HttpOnly cookie (NOT access token)
            if (!string.IsNullOrEmpty(result.RefreshToken))
            {
                Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, // HTTPS only
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
            }

            // Return ONLY access token in response body (NOT refresh token)
            return Ok(new
            {
                success = true,
                accessToken = result.AccessToken,
                message = result.Message
            });
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken)
        {
            var result = await _jwtService.RefreshTokenAsync();

            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            // Set new refresh token in HttpOnly cookie
            if (!string.IsNullOrEmpty(result.RefreshToken))
            {
                Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
            }

            // Return ONLY access token (refresh token is in cookie)
            return Ok(new
            {
                success = true,
                accessToken = result.AccessToken
            });
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Logout()
        {
            // Clear refresh token cookie
            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            return Ok(new { message = "Logged out successfully" });
        }
    }
}
