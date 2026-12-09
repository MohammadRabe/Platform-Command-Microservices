using CommandService.Models;

namespace CommandService.Data.Repo
{
    public interface IPlatformRepo : IRepo<Platform>
    {
        Task<bool> PlatformExistsAsync(int platformId);
        Task<bool> IsExternalPlatformExistAsync(int externalPlatformId);

    }
}