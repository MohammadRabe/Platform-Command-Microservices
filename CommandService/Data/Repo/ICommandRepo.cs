using CommandService.Models;

namespace CommandService.Data.Repo
{
    public interface ICommandRepo : IRepo<Command>
    {
        IQueryable<Command> GetCommandsForPlatformAsync(int platformId);
    }
}