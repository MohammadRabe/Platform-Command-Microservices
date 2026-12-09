using Microsoft.EntityFrameworkCore;

namespace PlatformService.Data.Repositories
{
    public class BaseRepository<T> : IRepo<T> where T : class
    {
        private readonly AppDbContext _context;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() >= 0);
        }

        public IQueryable<T> GetAllAsync()
        {
            return _context.Set<T>().AsNoTracking();
        }

        public async Task<T?> GetByIdAsync(int id,bool asNoTracking = true)
        {
            if(asNoTracking)
            {
                return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            }
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task CreateAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            await _context.Set<T>().AddAsync(entity);
        }

        public DbContext GetContext()
        {
            return _context;
        }
    }
}