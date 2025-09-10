using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
	public class Grade
	{
		public int Id { get; set; }

		[Required]
		public int Value { get; set; }

		public int StudentId { get; set; }
		public Student Student { get; set; }

		public int CourseId { get; set; }
		public Course Course { get; set; }

		public string? Comment { get; set; }
		// Devamsızlık için ek alanlar eklenebilir
	}
}
