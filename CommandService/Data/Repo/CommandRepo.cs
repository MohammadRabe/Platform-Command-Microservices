using CommandService.Data;
using CommandService.Data.Repo;
using CommandService.Models;
using Microsoft.EntityFrameworkCore;
    
namespace CommandService.Data.Repo
{
    public class CommandRepo : BaseRepo<Command>, ICommandRepo
    {
        public CommandRepo(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Command> GetCommandsForPlatformAsync(int platformId)
        {
            return  _context.Commands
                .Where(c => c.PlatformId == platformId);
        }
        

    }
}