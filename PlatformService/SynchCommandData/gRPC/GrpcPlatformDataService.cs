using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PlatformService.Data.Repositories;
using PlatformService.Models;

namespace PlatformService.SynchCommandData.Grpc
{
    public class GrpcPlatformDataService : GrpcPlatform.GrpcPlatformBase
    {
        private readonly IRepo<Platform> _repo;

        public GrpcPlatformDataService(IRepo<Platform> repo)
        {
            _repo = repo;
        }
        public override async Task<PlatformResponse> GetAllPlatforms(GetAllRequest request, ServerCallContext context)
        {
            var response = new PlatformResponse();
            var platforms = await _repo.GetAllAsync().ProjectToType<GrpcPlatformModel>().ToListAsync();
            response.Platform.AddRange(platforms);
            return response;
        }
    }
}
    