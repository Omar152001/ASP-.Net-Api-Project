using first.Filter;
using first.models.context;
using first.models.entity;
using first.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace first.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    //[HandleExceptionFilter]
    public class StudentController : ControllerBase
    {
        //public IBaseRepository<Student> _repo;
        private readonly IUnitOfWork _unitOfWork;


        private readonly ILogger<StudentController> _logger;
        public StudentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [Route("error")]
        public IActionResult GetErr()
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _unitOfWork.studentRepo.GetAll();
            return Ok(new { data = students, msg = "Students retrieved successfully" });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _unitOfWork.studentRepo.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(new { data = student, msg = "Student retrieved successfully" });
        }

        [HttpGet("{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            var students = _unitOfWork.studentRepo.GetAll().Where(s => s.name.Contains(name)).ToList();
            if (students.Count == 0)
            {
                return NotFound();
            }
            return Ok(new { data = students, msg = "Students retrieved successfully" });
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.studentRepo.Add(student);
                _unitOfWork.Complete();
                return Ok(new { data = student, msg = "Student added successfully" });
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        public IActionResult update(int id, Student student)
        {
            var existingStudent = _unitOfWork.studentRepo.GetById(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            else 
            {
                existingStudent.ssn = student.ssn;
                existingStudent.name = student.name;
                existingStudent.address = student.address;
                existingStudent.age = student.age;
                existingStudent.image = student.image;
                existingStudent.level = student.level;
                existingStudent.email = student.email;
                existingStudent.dateOfBirth = student.dateOfBirth;
                existingStudent.DepartmentId = student.DepartmentId;
                _unitOfWork.studentRepo.Edit(existingStudent);
                _unitOfWork.Complete();
                return Ok(new { data = existingStudent, msg = "Student updated successfully" });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingStudent = _unitOfWork.studentRepo.GetById(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            else
            {
                _unitOfWork.studentRepo.Delete(id);
                _unitOfWork.Complete();
                return Ok(new { msg = "Student deleted successfully" });
            }
        }

    }
}
