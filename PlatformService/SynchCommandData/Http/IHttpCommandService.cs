using PlatformService.Dtos;

namespace PlatformService.SynchCommandData.Http
{
    public interface IHttpCommandService
    {
        Task SendCommandAsync(PlatformPublishedSynchDto platform);
    }
}