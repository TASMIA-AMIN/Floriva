using FlorivaBusinessLogic.Interfaces; using FlorivaDataAccess.Data; using Microsoft.EntityFrameworkCore;
namespace FlorivaBusinessLogic.Repositories;
public class Repository<T>(FlorivaDbContext db):IRepository<T> where T:class {
 public IQueryable<T> Query()=>db.Set<T>().AsQueryable();
 public Task<T?> GetByIdAsync(int id)=>db.Set<T>().FindAsync(id).AsTask();
 public async Task AddAsync(T entity)=>await db.Set<T>().AddAsync(entity);
 public void Update(T entity)=>db.Set<T>().Update(entity);
 public void Remove(T entity)=>db.Set<T>().Remove(entity);
 public Task SaveAsync()=>db.SaveChangesAsync();
}
