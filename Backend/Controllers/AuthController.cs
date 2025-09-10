using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;
		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterRequest request)
		{
			var user = await _authService.RegisterAsync(request.Email, request.Password, request.Role, request.FullName);
			if (user == null)
				return BadRequest("Email already exists.");
			return Ok(new { user.Id, user.Email, user.Role, user.FullName });
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginRequest request)
		{
			var token = await _authService.LoginAsync(request.Email, request.Password);
			if (token == null)
				return Unauthorized("Invalid credentials.");
			return Ok(new { token });
		}
	}

	public class RegisterRequest
	{
		public string Email { get; set; }
		public string Password { get; set; }
		public UserRole Role { get; set; }
		public string? FullName { get; set; }
	}

	public class LoginRequest
	{
		public string Email { get; set; }
		public string Password { get; set; }
	}
}
