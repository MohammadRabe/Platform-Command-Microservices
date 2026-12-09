
using Microsoft.EntityFrameworkCore;

namespace PlatformService.Data.Repositories
{
    public interface IRepo<T>
    {
        DbContext GetContext();
        Task<bool> SaveChangesAsync();

        IQueryable<T> GetAllAsync();
        Task<T?> GetByIdAsync(int id,bool asNoTracking = true);
        Task CreateAsync(T entity);
    }
}