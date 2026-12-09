using PlatformService.Dtos;

namespace PlatformService.AsyncData
{
    public interface IMessageClient
    {
        Task PublishNewPlatform(PlatformPublishedDto platformPublishedDto);
        Task InitializeAsync();
        Task Dispose();
    }
}