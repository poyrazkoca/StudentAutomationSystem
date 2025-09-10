using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace Backend.Services
{
	public interface IAuthService
	{
		Task<User?> RegisterAsync(string email, string password, UserRole role, string? fullName = null);
		Task<string?> LoginAsync(string email, string password);
	}

	public class AuthService : IAuthService
	{
		private readonly AppDbContext _context;
		private readonly IConfiguration _config;

		public AuthService(AppDbContext context, IConfiguration config)
		{
			_context = context;
			_config = config;
		}

		public async Task<User?> RegisterAsync(string email, string password, UserRole role, string? fullName = null)
		{
			if (await _context.Users.AnyAsync(u => u.Email == email))
				return null;

			var user = new User
			{
				Email = email,
				PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
				Role = role,
				FullName = fullName
			};
			_context.Users.Add(user);
			await _context.SaveChangesAsync();
			return user;
		}

		public async Task<string?> LoginAsync(string email, string password)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
			if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
				return null;
			return GenerateJwtToken(user);
		}

		private string GenerateJwtToken(User user)
		{
			var claims = new[]
			{
				new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Role, user.Role.ToString()),
				new Claim("FullName", user.FullName ?? "")
			};
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
			var token = new JwtSecurityToken(
				issuer: _config["Jwt:Issuer"],
				audience: _config["Jwt:Audience"],
				claims: claims,
				expires: DateTime.Now.AddHours(8),
				signingCredentials: creds
			);
			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
