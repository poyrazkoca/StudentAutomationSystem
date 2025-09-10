using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class GradesController : ControllerBase
	{
		private readonly IGradeService _gradeService;
		public GradesController(IGradeService gradeService) { _gradeService = gradeService; }

		[HttpGet]
		[Authorize(Roles = "Admin,Teacher")]
		public async Task<IActionResult> GetAll() => Ok(await _gradeService.GetAllAsync());

		[HttpGet("{id}")]
		[Authorize]
		public async Task<IActionResult> GetById(int id) => Ok(await _gradeService.GetByIdAsync(id));

		[HttpPost]
		[Authorize(Roles = "Teacher")]
		public async Task<IActionResult> Create([FromBody] Grade grade) => Ok(await _gradeService.CreateAsync(grade));

		[HttpPut("{id}")]
		[Authorize(Roles = "Teacher")]
		public async Task<IActionResult> Update(int id, [FromBody] Grade grade) => Ok(await _gradeService.UpdateAsync(id, grade));

		[HttpDelete("{id}")]
		[Authorize(Roles = "Teacher")]
		public async Task<IActionResult> Delete(int id) => Ok(await _gradeService.DeleteAsync(id));
	}
}
