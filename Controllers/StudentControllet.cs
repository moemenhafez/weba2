using Microsoft.AspNetCore.Mvc;
using UMS.BLLV2.ApiResults;
using UMS.BLLV2.DTOs;
using UMS.BLLV2.Services.Interfaces;
using static UMS.BLLV2.ApiResults.ApiRsponseCode;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var response = await _service.GetAllStudents();

            if (response.Status == ApiResponseCode.NoContent)
            {
                return NoContent();
            }

            return StatusCode((int)response.Status, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var response = await _service.GetStudentById(id);

            return StatusCode((int)response.Status, response);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(
            StudentRequestDto student)
        {
            var response = await _service.AddStudent(student);

            return StatusCode((int)response.Status, response);
        }
    }
}
