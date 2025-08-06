namespace MONGODBDEMO.Repository;

public interface IRepository<T> where T : class
{
  Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken);
  Task<T> GetByIdAsync(string id, CancellationToken cancellationToken);
  Task CreateAsync(T entity, CancellationToken cancellationToken);
  Task UpdateAsync(string id, T entity, CancellationToken cancellationToken);
  Task DeleteAsync(string id, CancellationToken cancellationToken);

}
