using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Backend.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TeachersController : ControllerBase
	{
		private readonly ITeacherService _teacherService;
		public TeachersController(ITeacherService teacherService) { _teacherService = teacherService; }

		[HttpGet]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> GetAll() => Ok(await _teacherService.GetAllAsync());

		[HttpGet("{id}")]
		[Authorize]
		public async Task<IActionResult> GetById(int id) => Ok(await _teacherService.GetByIdAsync(id));

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Create([FromBody] Teacher teacher) => Ok(await _teacherService.CreateAsync(teacher));

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Update(int id, [FromBody] Teacher teacher) => Ok(await _teacherService.UpdateAsync(id, teacher));

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id) => Ok(await _teacherService.DeleteAsync(id));
	}
}
