using Microsoft.EntityFrameworkCore;
using UMS.DAL.Data;
using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>>
            GetAllStudents()
        {
            return await _context.students
                .AsNoTracking()
                .Include(s => s.Parent)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.students
                .AsNoTracking()
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student?> GetTrackedStudent(int id)
        {
            return await _context.students
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ParentExists(int id)
        {
            return await _context.parents
                .AnyAsync(p => p.Id == id);
        }

        public async Task<Student> AddStudent(Student student)
        {
            student.TenantId = _context.CurrentTenantId;

            _context.students.Add(student);

            await SaveAsync();

            return student;
        }

        public async Task UpdateStudent(Student student)
        {
            await SaveAsync();
        }

        public async Task DeleteStudent(Student student)
        {
            _context.students.Remove(student);

            await SaveAsync();
        }

        public async Task SaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "Database save failed.", ex);
            }
        }
    }
}