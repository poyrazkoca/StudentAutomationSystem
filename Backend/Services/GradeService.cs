using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IGradeService
    {
        Task<IEnumerable<Grade>> GetAllAsync();
        Task<Grade?> GetByIdAsync(int id);
        Task<Grade> CreateAsync(Grade grade);
        Task<Grade?> UpdateAsync(int id, Grade grade);
        Task<bool> DeleteAsync(int id);
    }

    public class GradeService : IGradeService
    {
        private readonly AppDbContext _context;
        public GradeService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Grade>> GetAllAsync() => await _context.Grades.Include(g => g.Student).Include(g => g.Course).ToListAsync();
        public async Task<Grade?> GetByIdAsync(int id) => await _context.Grades.Include(g => g.Student).Include(g => g.Course).FirstOrDefaultAsync(g => g.Id == id);
        public async Task<Grade> CreateAsync(Grade grade) { _context.Grades.Add(grade); await _context.SaveChangesAsync(); return grade; }
        public async Task<Grade?> UpdateAsync(int id, Grade grade) { var g = await _context.Grades.FindAsync(id); if (g == null) return null; g.Value = grade.Value; g.Comment = grade.Comment; await _context.SaveChangesAsync(); return g; }
        public async Task<bool> DeleteAsync(int id) { var g = await _context.Grades.FindAsync(id); if (g == null) return false; _context.Grades.Remove(g); await _context.SaveChangesAsync(); return true; }
    }
}
