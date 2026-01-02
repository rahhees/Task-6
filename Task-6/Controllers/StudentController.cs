using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_6.DTO;

using Task_6.Models;

namespace Task_6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
        )
        {
            var query = _context.Students.Include(s => s.Course).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(s =>
                    s.Name.ToLower().Contains(search) ||
                    s.Course.Name.ToLower().Contains(search));
            }

            var totalRecords = await query.CountAsync();

            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Age,
                    s.Email,
                    s.Phone,
                    s.Dob,
                    CourseName = s.Course.Name
                })
                .ToListAsync();

            return Ok(new
            {
                TotalRecords = totalRecords,
                Page = page,
                PageSize = pageSize,
                Data = students
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            return Ok(new { student.Id, student.Name, student.Email, Course = student.Course.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentCreate dto) // <--- FIX 2: Correct Class Name
        {
            // check if course exists
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null) return BadRequest("Invalid Course ID");

            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Dob = dto.Dob,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password,
                CourseId = dto.CourseId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // <--- FIX 3: Return a safe object instead of the raw entity (hides password)
            var response = new
            {
                student.Id,
                student.Name,
                student.Email,
                Course = course.Name // We fetched 'course' earlier, so we can use it here
            };

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentCreate dto) // <--- FIX 2: Correct Class Name
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Dob = dto.Dob;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.Password = dto.Password;
            student.CourseId = dto.CourseId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}