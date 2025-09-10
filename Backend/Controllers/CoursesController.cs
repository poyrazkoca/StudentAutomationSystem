using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CoursesController : ControllerBase
	{
		private readonly ICourseService _courseService;
		public CoursesController(ICourseService courseService) { _courseService = courseService; }

		[HttpGet]
		[Authorize]
		public async Task<IActionResult> GetAll() => Ok(await _courseService.GetAllAsync());

		[HttpGet("{id}")]
		[Authorize]
		public async Task<IActionResult> GetById(int id) => Ok(await _courseService.GetByIdAsync(id));

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Create([FromBody] Course course) => Ok(await _courseService.CreateAsync(course));

		[HttpPut("{id}")]
		[Authorize(Roles = "Teacher")]
		public async Task<IActionResult> Update(int id, [FromBody] Course course)
		{
			// Sadece kendi dersi ise güncelleyebilsin
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			// Burada ek kontrol eklenebilir
			return Ok(await _courseService.UpdateAsync(id, course));
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id) => Ok(await _courseService.DeleteAsync(id));
	}
}
