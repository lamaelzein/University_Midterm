using Microsoft.AspNetCore.Mvc;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.BLL.Services;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            IStudentService service,
            ILogger<StudentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(204)]
        public async Task<IActionResult> GetAllStudents()
        {
            return await Execute(
                () => _service.GetAllStudents());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            return await Execute(
                () => _service.GetStudentById(id));
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(
            StudentRequestDto dto)
        {
            return await Execute(
                () => _service.AddStudent(dto));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(
            int id, StudentRequestDto dto)
        {
            return await Execute(
                () => _service.UpdateStudent(id, dto));
        }

        [HttpPost("upsert")]
        public async Task<IActionResult> Upsert(
            StudentRequestDto dto)
        {
            return await Execute(
                () => _service.Upsert(dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            return await Execute(
                () => _service.DeleteStudent(id));
        }

        private async Task<IActionResult> Execute(
            Func<Task<ApiResponse>> action)
        {
            try
            {
                var response = await action();

                if (response.Status ==
                    ApiResponseCode.NoContent)
                {
                    return NoContent();
                }

                if (response.Status ==
                    ApiResponseCode.Created &&
                    response.Data is StudentResponseDto student)
                {
                    return CreatedAtAction(
                        nameof(GetStudentById),
                        new { id = student.Id },
                        response);
                }

                return StatusCode(
                    (int)response.Status,
                    response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Student operation failed");

                var response = new ApiResponse(
                    null,
                    "Internal server error",
                    ApiResponseCode.InternalServerError);

                return StatusCode(500, response);
            }
        }
    }
}