using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Model;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentDBContext _dbContext;
        public StudentController(StudentDBContext dBContext) 
        {
            _dbContext = dBContext;
        }
     
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            var students = await _dbContext.Student.ToListAsync();
            return Ok(students);
        }

        [HttpPost]
        public async Task<IActionResult> SaveStudent(Student student)
        {
           await _dbContext.Student.AddAsync(student);
           await _dbContext.SaveChangesAsync();
            return Ok(student);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent(Student student)
        {
            var record =await  _dbContext.Student.FindAsync(student.Id);
            if (record == null)
            {
                var notFoundResponse = new
                {
                    Status = "Error",
                    Message = "Student record not found."
                };
                return NotFound(notFoundResponse);
            }
            else
            {
                record.Name = student.Name;
                record.Email = student.Email;
                record.Mobile = student.Mobile;
                _dbContext.Update(record);
               await _dbContext.SaveChangesAsync();
                return Ok(record);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentById(int id)
        {
            var record = await _dbContext.Student.FindAsync(id);
            if(record!=null)
            {
                _dbContext.Student.Remove(record);
               await  _dbContext.SaveChangesAsync();
                return Ok(record);
            }
            else
            {
                var notFoundResponse = new
                {
                    Status = "Error",
                    Message = "Student record not found."
                };
                return NotFound(notFoundResponse);
            }
        }

    }
}
