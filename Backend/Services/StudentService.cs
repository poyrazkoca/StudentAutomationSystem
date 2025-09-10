using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student> CreateAsync(Student student);
        Task<Student?> UpdateAsync(int id, Student student);
        Task<bool> DeleteAsync(int id);
        Task<Student?> GetByEmailAsync(string email);
    }

    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Student>> GetAllAsync() => await _context.Students.Include(s => s.User).ToListAsync();
        public async Task<Student?> GetByIdAsync(int id) => await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        public async Task<Student> CreateAsync(Student student) { _context.Students.Add(student); await _context.SaveChangesAsync(); return student; }
        public async Task<Student?> UpdateAsync(int id, Student student) { var s = await _context.Students.FindAsync(id); if (s == null) return null; s.Name = student.Name; s.Surname = student.Surname; await _context.SaveChangesAsync(); return s; }
        public async Task<bool> DeleteAsync(int id) { var s = await _context.Students.FindAsync(id); if (s == null) return false; _context.Students.Remove(s); await _context.SaveChangesAsync(); return true; }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _context.Students.Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User != null && s.User.Email == email);
        }
    }
}
