using first.models.context;
using first.models.entity;
using first.Repos;

namespace first
{
    public class IUnitOfWorkImpl : IUnitOfWork
    {
        private readonly SchoolContext _context;
        public IDepartmentRepo departmentRepo { get; private set; }
        public IBaseRepository<Student> studentRepo { get; private set; }


        public IUnitOfWorkImpl(SchoolContext context)
        {
            _context = context;
            departmentRepo = new RepoImpl.DepartmentRepoImpl(_context);
            studentRepo = new RepoImpl.BaseRepoImpl<Student>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
