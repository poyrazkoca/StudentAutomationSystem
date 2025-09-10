using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Backend.Models
{
	public class Teacher
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public string Surname { get; set; }

		public int UserId { get; set; }
		public User User { get; set; }

		public ICollection<Course> Courses { get; set; }
	}
}
