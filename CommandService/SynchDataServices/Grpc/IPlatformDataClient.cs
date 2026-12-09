using CommandService.Models;

namespace PlatformService.SyncDataServices.Grpc
{
    public interface IPlatformDataClient
    {
        Task<IEnumerable<Platform>> ReturnAllPlatforms();
    }
}