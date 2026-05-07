using first.models.context;
using first.models.entity;
using first.Repos;
using Microsoft.EntityFrameworkCore;

namespace first.RepoImpl
{
    public class DepartmentRepoImpl : BaseRepoImpl<Department>, IDepartmentRepo
    {
        private readonly SchoolContext _context;
        public DepartmentRepoImpl(SchoolContext context): base(context)    
        {
            _context = context;
        }
        public IEnumerable<Department> GetDepartmentsWithStudents()
        {
            return _context.Departments.Include(d => d.Students).ToList();
        }
    }
}
