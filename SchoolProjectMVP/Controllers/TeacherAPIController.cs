using Microsoft.AspNetCore.Mvc;
using SchoolProjectMVP.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolProjectMVP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherAPIController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public TeacherAPIController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeacher(int id, [FromBody] Teacher updatedTeacher)
        {
            if (id != updatedTeacher.TeacherId)
                return BadRequest("ID mismatch.");

            if (string.IsNullOrWhiteSpace(updatedTeacher.Name))
                return BadRequest("Name required.");

            if (updatedTeacher.HireDate > DateTime.Now)
                return BadRequest("Hire date in future.");

            if (updatedTeacher.Salary < 0)
                return BadRequest("Salary must be positive.");

            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound("Teacher not found.");

            teacher.Name = updatedTeacher.Name;
            teacher.HireDate = updatedTeacher.HireDate;
            teacher.Salary = updatedTeacher.Salary;

            await _context.SaveChangesAsync();

            return Ok(teacher);
        }
    }
}
