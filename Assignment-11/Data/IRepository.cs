using GenericsApp.Models;

namespace GenericsApp.Data;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
    bool Remove(int id);
}
