namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(object id);
    Task AddAsync(T entity);
        Task UpdateAsync(T entity);
   Task DeleteAsync(object id);
        Task<bool> ExistsAsync(object id);
  }
}
