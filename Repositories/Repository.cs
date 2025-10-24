using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
 private readonly FUNewsManagementDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(FUNewsManagementDbContext context)
        {
_context = context;
    _dbSet = context.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
{
         return await _dbSet.ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(object id)
        {
   return await _dbSet.FindAsync(id);
  }

        public virtual async Task AddAsync(T entity)
  {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
 _dbSet.Update(entity);
       await _context.SaveChangesAsync();
      }

        public virtual async Task DeleteAsync(object id)
      {
            var entity = await GetByIdAsync(id);
    if (entity != null)
            {
            _dbSet.Remove(entity);
     await _context.SaveChangesAsync();
            }
        }

        public virtual async Task<bool> ExistsAsync(object id)
        {
            var entity = await GetByIdAsync(id);
            return entity != null;
        }
    }
}
