using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using student.api.Models;

namespace student.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentMasterController : ControllerBase
    {
        public readonly StudentDbContext _rep;

        public StudentMasterController(StudentDbContext rep)
        {
            _rep = rep;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _rep.Students.ToList();
            return Ok(students);
        }

        [HttpPost]
        public IActionResult GetStudents(Student student)
        {
            _rep.Students.Add(student);
            _rep.SaveChanges();
            return Ok(student);
        }

        [HttpPut]
        public IActionResult UpdateStuents(Student student)
        {
            var record = _rep.Students.Find(student.StudentId);
            if (record == null)
            {
                var notFoundResponse = new
                {
                    Stautus = "Error",
                    Message = "Student Record Not Found"
                };
                return NotFound(notFoundResponse);
            }
            else
            {
                record.StudentName = student.StudentName;
                record.email = student.email;
                record.city = student.city;
                record.MobileNo = student.MobileNo;
                record.state = student.state;
                record.addressLine1 = student.addressLine1;
                record.addressLine2 = student.addressLine2;
                return Ok(record);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id) 
        {
            var record = _rep.Students.Find(id);
            if (record == null)
            {
                var notFoundResponse = new
                {
                    Stautus = "Error",
                    Message = "Student Record Not Found"
                };
                return NotFound(notFoundResponse);
            }
            else
            {
                _rep.Students.Remove(record);
                _rep.SaveChanges();
                return Ok();
            }
        }

    }
}
