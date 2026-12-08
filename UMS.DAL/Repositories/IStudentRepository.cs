using UMS.DAL.Models;

namespace UMS.DAL.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllStudents();

        Task<Student?> GetStudentById(int id);

        Task<Student?> GetTrackedStudent(int id);

        Task<bool> ParentExists(int id);

        Task<Student> AddStudent(Student student);

        Task UpdateStudent(Student student);

        Task DeleteStudent(Student student);

        Task SaveAsync();
    }
}