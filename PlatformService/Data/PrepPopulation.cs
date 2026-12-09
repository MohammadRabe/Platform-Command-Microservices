using Microsoft.EntityFrameworkCore;
using PlatformService.Data.Repositories;
using PlatformService.Models;

namespace PlatformService.Data
{
    public static class PrepDb
    {
        public static async Task PrepPopulation(IApplicationBuilder app, bool isProd)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                await SeedData(serviceScope.ServiceProvider.GetService<IRepo<Platform>>(), isProd);
            }
        }
        private static async Task SeedData(IRepo<Platform>? platformRepo, bool isProd)
        {
            if(platformRepo == null)
            {
                throw new ArgumentNullException(nameof(platformRepo));
            }
            if(isProd)
            {
                Console.WriteLine("--> Attempting to apply migrations...");
                try
                {
                    var context = platformRepo.GetContext();
                    await context.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could not run migrations: {ex.Message}");
                }
            }
            if(await platformRepo.GetAllAsync().CountAsync() > 0)
            {
                Console.WriteLine("-----> We already have data <-----");
                return;
            }
            else
            {
                Console.WriteLine("-----> Seeding data <-----");
                await platformRepo.CreateAsync(new Platform() { Name = "Dot Net", Publisher = "Microsoft", Cost = "Free" });
                await platformRepo.CreateAsync(new Platform() { Name = "SQL Server Express", Publisher = "Microsoft", Cost = "Free" });
                await platformRepo.CreateAsync(new Platform() { Name = "Kubernetes", Publisher = "Cloud Native Computing Foundation", Cost = "Free" });
                await platformRepo.SaveChangesAsync();
            }
        }
    }
}
        
    
