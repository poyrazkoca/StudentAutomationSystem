using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class StudentsController : ControllerBase
	{
		private readonly IStudentService _studentService;
		public StudentsController(IStudentService studentService) { _studentService = studentService; }

		[HttpGet]
		[Authorize(Roles = "Admin,Teacher")]
		public async Task<IActionResult> GetAll() => Ok(await _studentService.GetAllAsync());

		[HttpGet("byEmail/{email}")]
		[Authorize(Roles = "Student")]
		public async Task<IActionResult> GetByEmail(string email)
		{
			var student = await _studentService.GetByEmailAsync(email);
			if (student == null) return NotFound();
			return Ok(student);
		}

		[HttpGet("{id}")]
		[Authorize]
		public async Task<IActionResult> GetById(int id) => Ok(await _studentService.GetByIdAsync(id));

		[HttpPost]
		[Authorize(Roles = "Admin,Teacher")]
		public async Task<IActionResult> Create([FromBody] Student student) => Ok(await _studentService.CreateAsync(student));

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Teacher")]
		public async Task<IActionResult> Update(int id, [FromBody] Student student) => Ok(await _studentService.UpdateAsync(id, student));

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin,Teacher")]
		public async Task<IActionResult> Delete(int id) => Ok(await _studentService.DeleteAsync(id));
	}
}
