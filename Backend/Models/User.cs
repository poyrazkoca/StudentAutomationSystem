using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
	public enum UserRole { Admin, Teacher, Student }

	public class User
	{
		public int Id { get; set; }

		[Required, EmailAddress]
		public string Email { get; set; }

		[Required]
		public string PasswordHash { get; set; }

		[Required]
		public UserRole Role { get; set; }

		public string? FullName { get; set; }
	}
}
