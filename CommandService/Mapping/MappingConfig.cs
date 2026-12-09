using Mapster;
using CommandService.Models;
using CommandService.Dtos;

namespace CommandService.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Command, CommandReadDto>();

        config.NewConfig<CommandCreateDto, Command>();

        config.NewConfig<Platform, PlatformReadDto>();
        config.NewConfig<PlatformPublishedDto, Platform>()
            .Map(dest => dest.ExternalId, src => src.Id);
    }
}