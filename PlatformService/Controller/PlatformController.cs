using Microsoft.AspNetCore.Mvc;
using PlatformService.Data.Repositories;
using PlatformService.Dtos;
using PlatformService.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PlatformService.SynchCommandData.Http;
using PlatformService.AsyncData;

namespace PlatformService.Contorller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformController : ControllerBase
    {
        private readonly IRepo<Platform> _repo;
        private readonly IHttpCommandService _httpCommandService;
        private readonly IMessageClient _messageClient;

        public PlatformController(IRepo<Platform> repo, IHttpCommandService httpCommandService, IMessageClient messageClient)
        {
            _repo = repo;
            _httpCommandService = httpCommandService;
            _messageClient = messageClient;
        }

        [HttpGet("platforms")]
        public async Task<ActionResult<IEnumerable<PlatformReadDto>>> GetPlatforms()
        {
            var platforms = await _repo.GetAllAsync().ProjectToType<PlatformReadDto>().ToListAsync();
            return Ok(platforms);
        }

        [HttpGet("platforms/{id}",Name = "GetPlatformById")]
        public async Task<ActionResult<PlatformReadDto>> GetPlatformById(int id)
        {
            var platform = await _repo.GetByIdAsync(id);
            if (platform == null)
            {
                return NotFound();
            }
            var platformDto = platform.Adapt<PlatformPublishedSynchDto>();
            return Ok(platformDto);
        }

        [HttpPost("platforms/create")]
        public async Task<ActionResult<PlatformReadDto>> CreatePlatform(PlatformCreateDto platformDto)
        {
            var platform = platformDto.Adapt<Platform>();
                await _repo.CreateAsync(platform);

            try
            {
                await _repo.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"--> couldn't create platform reason: {ex.Message}");
                return BadRequest("couldn't create platform");
            }
            // Send synchronously to CommandService
            //var createdPlatformDto = platform.Adapt<PlatformPublishedSynchDto>();

            // Send asynchronously to CommandService
            var createdPlatformDto = platform.Adapt<PlatformPublishedDto>();
            createdPlatformDto.Event = "Platform_Published"; 
            try
            {
                // Send synchronously to CommandService
                //await _httpCommandService.SendCommandAsync(createdPlatformDto);

                // Send asynchronously to CommandService
                await _messageClient.PublishNewPlatform(createdPlatformDto);

            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"--> Could not send asynchronously to CommandService: {ex.Message}");
            }

            return CreatedAtRoute(nameof(GetPlatformById), new { id = createdPlatformDto.Id }, createdPlatformDto);
        }
    }
}