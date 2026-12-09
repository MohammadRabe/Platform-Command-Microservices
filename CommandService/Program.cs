using System.Reflection;
using CommandService.AsyncMessageData;
using CommandService.Data;
using CommandService.Data.DBPrep;
using CommandService.Data.Repo;
using CommandService.Data.UOW;
using CommandService.EventProcessing;
using CommandService.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using PlatformService.SyncDataServices.Grpc;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();





    Console.WriteLine("--> Using SqlServer Db");
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("CommandServiceConn")));

// mapping configuration
// cuz register file config is at the same assembly as Program.cs

TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());


// DI 
builder.Services.AddScoped<ICommandRepo, CommandRepo>();
builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();
builder.Services.AddScoped<IUOW, UOW>();
builder.Services.AddSingleton<IEventProcessor, EventProcessor>();
builder.Services.AddScoped<IPlatformDataClient, PlatformDataClient>();

// background service
builder.Services.AddHostedService<MessageSubscriber>();

var app = builder.Build();
app.MapControllers();
// Configure Swagger

    app.UseSwagger();
    app.UseSwaggerUI();


Console.WriteLine($"--> Applying Migrations...");
using var scope = app.Services.CreateScope();
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await dbContext.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Could not run migrations: {ex.Message}");
    }
}

await PrepData.PrepPopulation(app);
app.Run();