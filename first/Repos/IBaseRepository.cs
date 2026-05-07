namespace first.Repos
{
    public interface IBaseRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Edit(T entity);
        void Delete(int id);
    }
}
