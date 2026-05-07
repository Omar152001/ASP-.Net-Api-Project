using first.models.context;
using first.Repos;

namespace first.RepoImpl
{
    public class BaseRepoImpl<T> : IBaseRepository<T> where T : class
    {
        public readonly SchoolContext _context;
        public BaseRepoImpl(SchoolContext context) 
        {
            _context = context;
        }
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            // _context.SaveChanges();
        }

        public void Delete(int id)
        {
            _context.Set<T>().Remove(GetById(id));
            // _context.SaveChanges();
        }

        public void Edit(T entity)
        {
            _context.Set<T>().Update(entity);
            // _context.SaveChanges();
        }

        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }
    }
}
