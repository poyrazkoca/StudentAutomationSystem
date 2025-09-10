using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course> CreateAsync(Course course);
        Task<Course?> UpdateAsync(int id, Course course);
        Task<bool> DeleteAsync(int id);
    }

    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        public CourseService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Course>> GetAllAsync() => await _context.Courses.Include(c => c.Teacher).ToListAsync();
        public async Task<Course?> GetByIdAsync(int id) => await _context.Courses.Include(c => c.Teacher).FirstOrDefaultAsync(c => c.Id == id);
        public async Task<Course> CreateAsync(Course course) { _context.Courses.Add(course); await _context.SaveChangesAsync(); return course; }
        public async Task<Course?> UpdateAsync(int id, Course course) { var c = await _context.Courses.FindAsync(id); if (c == null) return null; c.Name = course.Name; c.Status = course.Status; await _context.SaveChangesAsync(); return c; }
        public async Task<bool> DeleteAsync(int id) { var c = await _context.Courses.FindAsync(id); if (c == null) return false; _context.Courses.Remove(c); await _context.SaveChangesAsync(); return true; }
    }
}
