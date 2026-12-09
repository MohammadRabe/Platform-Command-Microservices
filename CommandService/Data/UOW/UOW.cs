using System.Threading.Tasks;
using CommandService.Data.Repo;

namespace CommandService.Data.UOW
{
    public interface IUOW
    {
        IPlatformRepo PlatformRepo { get; }
        ICommandRepo CommandRepo { get; }
        Task<bool> SaveChangesAsync();
    }
    public class UOW : IUOW
    {
        private readonly AppDbContext _context;

        public IPlatformRepo PlatformRepo { get; private set; }
        public ICommandRepo CommandRepo { get; private set; }
        public UOW(AppDbContext context)
        {
            _context = context;
            PlatformRepo = new PlatformRepo(_context);
            CommandRepo = new CommandRepo(_context);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}