
using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        private static List<Student> students = new List<Student>
        {
            new Student { StudentId = 1, Name = "Abdullah", Department = "CSE" },
            new Student { StudentId = 2, Name = "Arun", Department = "IT" },
            new Student { StudentId = 3, Name = "Kumar", Department = "ECE" }
        };

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            try
            {
                // Simulate an unexpected error for testing
                if (id == 999)
                {
                    throw new InvalidOperationException("Simulated unexpected error.");
                }

                var student = students.FirstOrDefault(s => s.StudentId == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found", id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} was retrieved successfully", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected error occurred while retrieving student ID {StudentId}", id);

                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}
