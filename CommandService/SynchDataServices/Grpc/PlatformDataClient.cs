using CommandService.Models;
using Grpc.Net.Client;
using Mapster;
using static PlatformService.GrpcPlatform;

namespace PlatformService.SyncDataServices.Grpc
{
    public class PlatformDataClient : IPlatformDataClient
    {
        private readonly IConfiguration _config;

        public PlatformDataClient(IConfiguration configuration)
        {
            _config = configuration;
        }
        public  Task<IEnumerable<Platform>> ReturnAllPlatforms()
        {
            Console.WriteLine($"--> Calling GRPC Service {_config["GrpcPlatform"]} <--");
            var channel = GrpcChannel.ForAddress(_config["GrpcPlatform"]!);
            var client = new GrpcPlatformClient(channel);
            var request = new GetAllRequest();
            try
            {
                var platforms =  client
                .GetAllPlatforms(request)
                .Platform
                .Select(p => p.Adapt<Platform>());
                return Task.FromResult(platforms);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error calling GRPC Service: {ex.Message} <--");
                throw;
            }
        }   
    }
}