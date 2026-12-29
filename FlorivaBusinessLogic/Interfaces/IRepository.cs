using System.Linq.Expressions;
namespace FlorivaBusinessLogic.Interfaces;
public interface IRepository<T> where T:class { IQueryable<T> Query(); Task<T?> GetByIdAsync(int id); Task AddAsync(T entity); void Update(T entity); void Remove(T entity); Task SaveAsync(); }
