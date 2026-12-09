using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.Data.Repositories;
using PlatformService.Models;
using Mapster;
using PlatformService.Dtos;
using PlatformService.SynchCommandData.Http;
using PlatformService.AsyncData;
using PlatformService.SynchCommandData.Grpc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddOpenApi();


// Db Configuration

    Console.WriteLine("--> Using SqlServer Db");
    builder.Services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("PlatformConn")));


// DI Configuration
builder.Services.AddScoped<IRepo<Platform>, PlatformRepo>();
builder.Services.AddSingleton<IMessageClient, MessageClient>();
builder.Services.AddGrpc();

// Mapping Configuration
builder.Services.AddMapster();
var config = TypeAdapterConfig.GlobalSettings;
config.Scan(typeof(Program).Assembly);

// Http Client Configuration
builder.Services.AddHttpClient<IHttpCommandService, HttpCommandService>();

// adding swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();



//app.UseHttpsRedirection();
app.MapControllers();
app.MapGrpcService<GrpcPlatformDataService>();
app.MapGet("/protos/platforms.proto", async context =>
{
    await context.Response.WriteAsync(File.ReadAllText("Protos/platforms.proto"));
});

await PrepDb.PrepPopulation(app,builder.Environment.IsProduction());

app.Run();

