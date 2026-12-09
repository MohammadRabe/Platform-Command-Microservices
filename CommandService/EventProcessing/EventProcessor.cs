using System.Text.Json;
using CommandService.Data.Repo;
using CommandService.Dtos;
using CommandService.Models;
using Mapster;
#nullable disable
namespace CommandService.EventProcessing
{
    public class EventProcessor : IEventProcessor
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EventProcessor(IServiceScopeFactory scopeFactory)
        {
	    Console.WriteLine("Event Processor Object's been created......");
            _scopeFactory = scopeFactory;
        }
        public async Task ProcessEvent(string message)
        {
	    
            PlatformPublishedDto deserializedPlatformDto = null;
	    try{
	    
            deserializedPlatformDto  = JsonSerializer.Deserialize<PlatformPublishedDto>(message);
		}
            catch(Exception ex){
	    Console.WriteLine($"Couldn't deserialize the message, reason:{ex.Message}");
}
	    
            if(deserializedPlatformDto == null)
            {
                Console.WriteLine("--> Could not deserialize the message to PlatformPublishedDto");
                return;
            }
            // Get the event type
	                var eventType = GetEventType(deserializedPlatformDto.Event);
            switch (eventType)
            {
                case EventType.PlatformPublished:
		    
                    var platformAdded = await AddPlatform(deserializedPlatformDto);
                    if(platformAdded)
                    {
                        Console.WriteLine("--> Platform added successfully");
                    }
                    else
                    {
                        Console.WriteLine("--> Platform was not added");
                    }
                    break;
                default:
                    Console.WriteLine("--> Could not determine the event type <--");
                    break;
            }

            
        }
        private async Task<bool> AddPlatform(PlatformPublishedDto platformPublishedDto)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var platformRepo = scope.ServiceProvider.GetService<IPlatformRepo>();
                if(platformRepo is null)
                {
                    Console.WriteLine("--> Could not get IPlatformRepo from DI container");
                    return false;
                }
                var isPlatformExist = await platformRepo.IsExternalPlatformExistAsync(platformPublishedDto.Id);
                if (isPlatformExist)
                {
                    Console.WriteLine("--> Platform already exists");
                    return false;
                }
                var platform = platformPublishedDto.Adapt<Platform>();
		platform.Id = 0;

                try
                {
                    await platformRepo.CreateAsync(platform);
			
                    if(!await platformRepo.SaveChangesAsync())
                    {
                        return false;
                    }
                    Console.WriteLine("--> Platform added");
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could not add platform to DB: {ex.Message}");
                    return false;
                }
            }
        }
        private EventType GetEventType(string eventMessage)
        {

            switch (eventMessage)
            {
                case string m when m.Contains("Platform_Published"):
                    Console.WriteLine("--> Platform Published Event Detected <--");
                    return EventType.PlatformPublished;
                default:
                    Console.WriteLine("--> Could not determine the event type <--");
                    return EventType.Undetermined;
            }
        }

    }
    enum EventType
    {
        PlatformPublished,
        Undetermined
    }
}