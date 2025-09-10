using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Backend.Models
{
	public class Student
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public string Surname { get; set; }

		public int UserId { get; set; }
		public User User { get; set; }

		public ICollection<Grade> Grades { get; set; }
		// Devamsızlık için Attendance eklenebilir
	}
}
