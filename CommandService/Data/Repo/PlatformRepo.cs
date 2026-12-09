using CommandService.Models;
using Microsoft.EntityFrameworkCore;

namespace CommandService.Data.Repo
{
    public class PlatformRepo : BaseRepo<Platform>, IPlatformRepo
    {
        public PlatformRepo(AppDbContext context) : base(context)
        {
        }


        public async Task<bool> PlatformExistsAsync(int platformId)
        {
            return  await _context.Platforms.AnyAsync(p => p.Id == platformId);
        }
        public async Task<bool> IsExternalPlatformExistAsync(int externalPlatformId)
        {
            return await _context.Platforms.AnyAsync(p => p.ExternalId.Equals(externalPlatformId));
        }
    }
}