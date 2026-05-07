using first.models.entity;
using first.Repos;

namespace first
{
    public interface IUnitOfWork : IDisposable
    {
        IDepartmentRepo departmentRepo { get; }
        IBaseRepository<Student> studentRepo { get;}

        int Complete();
    }
}
