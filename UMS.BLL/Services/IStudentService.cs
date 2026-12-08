using UMS.BLL.ApiResults;
using UMS.BLL.Dto;

namespace UMS.BLL.Services
{
    public interface IStudentService
    {
        Task<ApiResponse> GetAllStudents();

        Task<ApiResponse> GetStudentById(int id);

        Task<ApiResponse> AddStudent(
            StudentRequestDto dto);

        Task<ApiResponse> UpdateStudent(
            int id, StudentRequestDto dto);

        Task<ApiResponse> Upsert(
            StudentRequestDto dto);

        Task<ApiResponse> DeleteStudent(int id);
    }
}