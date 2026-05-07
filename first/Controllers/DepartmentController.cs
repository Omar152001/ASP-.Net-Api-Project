using first;
using first.models.context;
using first.models.Dtos;
using first.models.entity;
using first.Repos;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class DepartmentController : ControllerBase
{
    //public IDepartmentRepo _repo { get; set; }
    private readonly IUnitOfWork _unitOfWork;
    public DepartmentController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var departments = _unitOfWork.departmentRepo.GetDepartmentsWithStudents();

        var result = departments.Adapt<List<DepartmentDto>>();

        return Ok(new { data = result });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var department = _unitOfWork.departmentRepo.GetById(id);
        if (department == null)
        {
            return NotFound();
        }
        return Ok(new { data = department, msg = "Department retrieved successfully" });
    }
    [HttpPost]
    public IActionResult Add(Department department)
    {
        if (ModelState.IsValid)
        {
            _unitOfWork.departmentRepo.Add(department);
            _unitOfWork.Complete();
            return Ok(new { data = department, msg = "Department added successfully" });
        }
        else
        {
            return BadRequest();
        }
    }

    [HttpPut("{id}")]
    public IActionResult update(int id, Department department)
    {
        var existingDepartment = _unitOfWork.departmentRepo.GetById(id);
        if (existingDepartment == null)
        {
            return NotFound();
        }
        else
        {
            existingDepartment.Name = department.Name;
            existingDepartment.Location = department.Location;
            existingDepartment.PhoneNumber = department.PhoneNumber;
            existingDepartment.Manager = department.Manager;
            _unitOfWork.departmentRepo.Edit(existingDepartment);
            _unitOfWork.Complete();
            return Ok(new { data = existingDepartment, msg = "Department updated successfully" });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existingDepartment = _unitOfWork.departmentRepo.GetById(id);
        if (existingDepartment == null)
        {
            return NotFound();
        }
        else
        {
            _unitOfWork.departmentRepo.Delete(id);
            _unitOfWork.Complete();
            return Ok(new { msg = "Department deleted successfully" });
        }
    }

}
