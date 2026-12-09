using Mapster;
using PlatformService.Models;
using PlatformService.Dtos;

namespace PlatformService.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
       config.NewConfig<Platform, PlatformPublishedDto>();
       config.NewConfig<Platform, PlatformPublishedSynchDto>()
       .Map(dest => dest.ExternalId, src => src.Id.ToString());
       config.NewConfig<Platform, GrpcPlatformModel>()
       .Map(dest => dest.PlatformId, src => src.Id);
    }
}