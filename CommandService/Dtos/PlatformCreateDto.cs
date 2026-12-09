using System.ComponentModel.DataAnnotations;

namespace CommandService.Dtos
{
    # nullable disable
    public class PlatformCreateDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int ExternalId { get; set; }
    }
}