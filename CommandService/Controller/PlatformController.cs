using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommandService.Data.Repo;
using CommandService.Data.UOW;
using CommandService.Dtos;
using CommandService.Models;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CommandService.Controllers
{
    [ApiController]
    [Route("api/command/[controller]")]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformRepo _platformRepo;
        private readonly ICommandRepo _commandRepo;
        private readonly IUOW _uow;
        public PlatformController(IPlatformRepo platformRepo, ICommandRepo commandRepo, IUOW uow)
        {
            _platformRepo = platformRepo;
            _commandRepo = commandRepo;
            _uow = uow;
        }
        [HttpGet("getAllPlatforms")]
        public async Task<ActionResult<IEnumerable<PlatformReadDto>>> GetAllPlatforms()
        {
            Console.WriteLine("--> Hit GetAllPlatforms");
            var platforms = await _platformRepo.GetAll().ProjectToType<PlatformReadDto>().ToListAsync();
            return Ok(platforms);
        }
        [HttpGet("{platformId}/commands")]
        public async Task<ActionResult<IEnumerable<Command>>> GetCommandsForPlatform(int platformId)
        {
            Console.WriteLine($"--> Hit GetCommandsForPlatform: {platformId}");
            if(!await _platformRepo.PlatformExistsAsync(platformId))
            {
                Console.WriteLine($"--> Platform with id {platformId} not found.");
                return NotFound();
            }
            return Ok(await _commandRepo.GetAll().Where(c => c.PlatformId == platformId).ProjectToType<CommandReadDto>().ToListAsync());
        }

    [HttpGet("get-command-for-platform/{platformId}/{commandId}")]
    public async Task<ActionResult<CommandReadDto>> GetCommandForPlatform(int platformId, int commandId)
        {
            Console.WriteLine($"--> Hit GetCommandForPlatform: {platformId} / {commandId}");
            if(!await _platformRepo.PlatformExistsAsync(platformId))
            {
                Console.WriteLine($"--> Platform with id {platformId} not found.");
                return NotFound();
            }
            var command =  await _commandRepo.GetAll().Where(c => c.PlatformId == platformId && c.Id == commandId).ProjectToType<CommandReadDto>().FirstOrDefaultAsync();
            if(command == null)
            {
                Console.WriteLine($"--> Command with id {commandId} not found for platform {platformId}.");
                return NotFound();
            }
            return Ok(command);
        }

        [HttpPost("createPlatform")]
        public async Task<ActionResult<PlatformReadDto>> CreatePlatform(PlatformCreateDto model)
        {
            Console.WriteLine($"--> Hit CreatePlatform <--");
            var platform = await _uow.PlatformRepo.CreateAsync(model.Adapt<Platform>());
            try
            {
                 await _uow.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error saving platform: {ex.Message}");
                return BadRequest("Error saving platform");
            }
            return Created(nameof(CreatePlatform), platform);
        }

        [HttpPost("createCommand")]
        public async Task<ActionResult<CommandReadDto>> CreateCommand(CommandCreateDto model)
        {
        
            Console.WriteLine($"--> Hit CreateCommand <--");
            //Console.WriteLine($"--> Command: {model.CommandLine} for PlatformId: {model.PlatformId}");
            if(!await _platformRepo.PlatformExistsAsync(model.PlatformId))
            {
                Console.WriteLine($"--> Platform with id {model.PlatformId} not found.");
                return NotFound();
            }
            var command = await _uow.CommandRepo.CreateAsync(model.Adapt<Command>());
            try
            {
                 await _uow.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error saving command: {ex.Message}");
                return BadRequest("Error saving command");
            }
            
            return Created(nameof(GetCommandForPlatform), command);

        }





        [HttpPost("/post-test")]
        public ActionResult TestInBoundConnection(){
            Console.WriteLine("Inbound POST # Command Service");
            return Ok("Inbound test from platform controller");
        }
        [HttpGet]
        public ActionResult Get(){
            Console.WriteLine("Inbound GET # Command Service");
            return Ok("Inbound test from platform controller");
        }
    }
}