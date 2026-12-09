using System.ComponentModel.DataAnnotations;

namespace CommandService.Dtos
{
    # nullable disable
    public class PlatformPublishedDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Event { get; set; }=string.Empty;
    }
}