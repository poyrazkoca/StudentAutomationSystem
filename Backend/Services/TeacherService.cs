using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface ITeacherService
    {
        Task<IEnumerable<Teacher>> GetAllAsync();
        Task<Teacher?> GetByIdAsync(int id);
        Task<Teacher> CreateAsync(Teacher teacher);
        Task<Teacher?> UpdateAsync(int id, Teacher teacher);
        Task<bool> DeleteAsync(int id);
    }

    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        public TeacherService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Teacher>> GetAllAsync() => await _context.Teachers.Include(t => t.User).ToListAsync();
        public async Task<Teacher?> GetByIdAsync(int id) => await _context.Teachers.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
        public async Task<Teacher> CreateAsync(Teacher teacher) { _context.Teachers.Add(teacher); await _context.SaveChangesAsync(); return teacher; }
        public async Task<Teacher?> UpdateAsync(int id, Teacher teacher) { var t = await _context.Teachers.FindAsync(id); if (t == null) return null; t.Name = teacher.Name; t.Surname = teacher.Surname; await _context.SaveChangesAsync(); return t; }
        public async Task<bool> DeleteAsync(int id) { var t = await _context.Teachers.FindAsync(id); if (t == null) return false; _context.Teachers.Remove(t); await _context.SaveChangesAsync(); return true; }
    }
}
