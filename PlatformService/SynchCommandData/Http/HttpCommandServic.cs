using System.Text;
using System.Text.Json;
using PlatformService.Dtos;

namespace PlatformService.SynchCommandData.Http
{
    public class HttpCommandService : IHttpCommandService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public HttpCommandService(HttpClient httpClient,IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task SendCommandAsync(PlatformPublishedSynchDto platform)
        {
            
            var httpContent = new StringContent(
                JsonSerializer.Serialize(platform),
                Encoding.UTF8,
                "application/json"
            );
            var response = await _httpClient.PostAsync(_configuration["CommandService"], httpContent);
            if(response.IsSuccessStatusCode)
            {
                Console.WriteLine("--> Sync POST to CommandService was OK!");
            }
            else
            {
                Console.WriteLine("--> Sync POST to CommandService was NOT OK!");
            }
            return;
        }   
    }
}