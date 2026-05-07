using first.models.entity;

namespace first.Repos
{
    public interface IDepartmentRepo: IBaseRepository<Department>
    {
        IEnumerable<Department> GetDepartmentsWithStudents();

    }
}
