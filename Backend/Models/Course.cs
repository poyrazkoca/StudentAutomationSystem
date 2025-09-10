using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Backend.Models
{
	public enum CourseStatus { NotStarted, InProgress, Finished }

	public class Course
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; }

		public CourseStatus Status { get; set; } = CourseStatus.NotStarted;

		public int TeacherId { get; set; }
		public Teacher Teacher { get; set; }

		public ICollection<Grade> Grades { get; set; }
		// Öğrenci ekleme/çıkarma için Grade veya ayrı bir tablo kullanılabilir
	}
}
