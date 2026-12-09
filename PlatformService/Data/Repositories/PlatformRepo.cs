using PlatformService.Models;

namespace PlatformService.Data.Repositories
{
    public class PlatformRepo : BaseRepository<Platform>
    {
        public PlatformRepo(AppDbContext context) : base(context)
        {
        }
    }

    
}