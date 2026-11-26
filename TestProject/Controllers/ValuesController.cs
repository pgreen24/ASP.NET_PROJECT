using Microsoft.AspNetCore.Mvc;
using TestProject.Models;
using TestProject.services;

namespace TestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public ValuesController(IStudentService stdservice)
        {
            _studentService = stdservice;
        }

        [HttpGet("GetStudentName")]
        public IActionResult GetStudentName()
        {
            return Ok(new
            {
                Name = _studentService.GetStudentName(),
                Age = _studentService.GetStudentAge()
            });
        }

        [HttpPost("VerifyPassword")]
        public IActionResult VerifyPassword([FromBody] EnterPasswordRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Password is required." });
            }

            if (!_studentService.VerifyPassword(request.Password))
            {
                return Unauthorized(new { message = "Invalid password!" });
            }

            return Ok(new
            {
                message = "Login successful!",
                name = _studentService.GetStudentName(),
                age = _studentService.GetStudentAge()
            });
        }

        [HttpPost("ChangePassword")]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.OldPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { message = "Old and new password required." });
            }

            if (!_studentService.ChangePassword(request.OldPassword, request.NewPassword))
            {
                return BadRequest(new { message = "Old password wrong or same as new!" });
            }

            return Ok(new { message = "Password changed successfully!" });
        }
    }
}