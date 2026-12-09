using CommandService.Data.Repo;
using CommandService.Models;
using PlatformService.SyncDataServices.Grpc;

namespace CommandService.Data.DBPrep
{
    public static class PrepData
    {
        public static async Task PrepPopulation(IApplicationBuilder app)
        {
            
            using(var serviceScope = app.ApplicationServices.CreateScope())
            {
                var platformService = serviceScope.ServiceProvider.GetService<IPlatformDataClient>();
                var platforms = await platformService!.ReturnAllPlatforms();
                await SeedData(serviceScope.ServiceProvider.GetService<IPlatformRepo>()!, platforms);
            }
        }
        private static async Task SeedData(IPlatformRepo repo, IEnumerable<Platform> platforms)
        {
            int cnt = 0;
            foreach(var plat in platforms)
            {
                if(!await repo.IsExternalPlatformExistAsync(plat.ExternalId))
                {
                    cnt++;
                    await repo.CreateAsync(plat);
                    await repo.SaveChangesAsync();
                }
            }
            Console.WriteLine($"--> Seeding Data completed. ({cnt}) platforms added.");
        }
    }
}