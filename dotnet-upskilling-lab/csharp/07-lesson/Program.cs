// 07 - Generics
public interface IRepository<T> where T : class, new()
{
    T GetById(int id);
    void Add(T entity);
}

public class GenericRepo<T> : IRepository<T> where T : class, new()
{
    public T GetById(int id) => new T();
    public void Add(T entity) { }
}

var repo = new GenericRepo<Ticket>();
