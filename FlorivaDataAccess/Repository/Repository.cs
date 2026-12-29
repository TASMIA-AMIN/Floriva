using Microsoft.EntityFrameworkCore;
using FlorivaDataAccess.Data;

namespace FlorivaDataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext dbContext;
        protected readonly DbSet<T> dbSet;

        public Repository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.dbSet = dbContext.Set<T>();
        }

        public List<T> GetAll()
        {
            return this.dbSet.ToList();
        }

        public T GetById(int id)
        {
            return this.dbSet.Find(id);
        }

        public void Add(T entity)
        {
            this.dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            this.dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            this.dbSet.Remove(entity);
        }

        public void Save()
        {
            this.dbContext.SaveChanges();
        }
    }
}