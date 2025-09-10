using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IAttendanceService
    {
        Task<IEnumerable<Attendance>> GetAllAsync();
        Task<Attendance?> GetByIdAsync(int id);
        Task<Attendance> CreateAsync(Attendance attendance);
        Task<Attendance?> UpdateAsync(int id, Attendance attendance);
        Task<bool> DeleteAsync(int id);
    }

    public class AttendanceService : IAttendanceService
    {
        private readonly AppDbContext _context;
        public AttendanceService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Attendance>> GetAllAsync() => await _context.Attendances.Include(a => a.Student).Include(a => a.Course).ToListAsync();
        public async Task<Attendance?> GetByIdAsync(int id) => await _context.Attendances.Include(a => a.Student).Include(a => a.Course).FirstOrDefaultAsync(a => a.Id == id);
        public async Task<Attendance> CreateAsync(Attendance attendance) { _context.Attendances.Add(attendance); await _context.SaveChangesAsync(); return attendance; }
        public async Task<Attendance?> UpdateAsync(int id, Attendance attendance) { var a = await _context.Attendances.FindAsync(id); if (a == null) return null; a.IsPresent = attendance.IsPresent; a.Date = attendance.Date; await _context.SaveChangesAsync(); return a; }
        public async Task<bool> DeleteAsync(int id) { var a = await _context.Attendances.FindAsync(id); if (a == null) return false; _context.Attendances.Remove(a); await _context.SaveChangesAsync(); return true; }
    }
}
