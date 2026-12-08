using AutoMapper;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;
using UMS.DAL.Repositories;

namespace UMS.BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        private readonly IMapper _mapper;

        public StudentService(
            IStudentRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // GET ALL
        public async Task<ApiResponse> GetAllStudents()
        {
            var students =
                await _repository.GetAllStudents();

            if (!students.Any())
            {
                return new ApiResponse(
                    null,
                    "No students found.",
                    ApiResponseCode.NoContent);
            }

            var data = _mapper.Map<
                IEnumerable<StudentResponseDto>>(students);

            return new ApiResponse(
                data,
                "Students retrieved successfully",
                ApiResponseCode.Success);
        }

        // GET BY ID
        public async Task<ApiResponse> GetStudentById(int id)
        {
            var student =
                await _repository.GetStudentById(id);

            if (student == null)
            {
                return new ApiResponse(
                    null,
                    "Student not found",
                    ApiResponseCode.NotFound);
            }

            var data =
                _mapper.Map<StudentResponseDto>(student);

            return new ApiResponse(
                data,
                "Success",
                ApiResponseCode.Success);
        }

        // ADD
        public async Task<ApiResponse> AddStudent(
            StudentRequestDto dto)
        {
            if (dto.Id != 0)
            {
                return new ApiResponse(
                    null,
                    "Id must be zero when adding",
                    ApiResponseCode.BadRequest);
            }

            return await Upsert(dto);
        }

        // UPDATE
        public async Task<ApiResponse> UpdateStudent(
            int id, StudentRequestDto dto)
        {
            if (id <= 0 ||
                (dto.Id != 0 && dto.Id != id))
            {
                return new ApiResponse(
                    null,
                    "Invalid student ID",
                    ApiResponseCode.BadRequest);
            }

            dto.Id = id;

            return await Upsert(dto);
        }

        // ADD OR UPDATE
        public async Task<ApiResponse> Upsert(
            StudentRequestDto dto)
        {
            if (dto.Id < 0 ||
                string.IsNullOrWhiteSpace(dto.Fname) ||
                string.IsNullOrWhiteSpace(dto.Lname))
            {
                return new ApiResponse(
                    null,
                    "Invalid student information",
                    ApiResponseCode.BadRequest);
            }

            bool parentExists =
                await _repository.ParentExists(dto.ParentID);

            if (!parentExists)
            {
                return new ApiResponse(
                    null,
                    "Parent does not exist",
                    ApiResponseCode.BadRequest);
            }

            if (dto.Id == 0)
            {
                // INSERT
                var student = _mapper.Map<Student>(dto);

                student.CreationDate = DateTime.UtcNow;

                student.ModificationDate = DateTime.UtcNow;

                await _repository.AddStudent(student);

                var savedStudent =
                    await _repository.GetStudentById(student.Id);

                var data = _mapper.Map<StudentResponseDto>(
                    savedStudent ?? student);

                return new ApiResponse(
                    data,
                    "Student created successfully",
                    ApiResponseCode.Created);
            }
            else
            {
                // UPDATE
                var student =
                    await _repository.GetTrackedStudent(dto.Id);

                if (student == null)
                {
                    return new ApiResponse(
                        null,
                        "Student not found",
                        ApiResponseCode.NotFound);
                }

                _mapper.Map(dto, student);

                student.ModificationDate = DateTime.UtcNow;

                await _repository.UpdateStudent(student);

                return new ApiResponse(
                    null,
                    "Student updated successfully",
                    ApiResponseCode.NoContent);
            }
        }

        // DELETE
        public async Task<ApiResponse> DeleteStudent(int id)
        {
            var student =
                await _repository.GetTrackedStudent(id);

            if (student == null)
            {
                return new ApiResponse(
                    null,
                    "Student not found",
                    ApiResponseCode.NotFound);
            }

            await _repository.DeleteStudent(student);

            return new ApiResponse(
                null,
                "Student deleted successfully",
                ApiResponseCode.NoContent);
        }
    }
}