using System.ComponentModel.DataAnnotations;

namespace CommandService.Dtos
{
    # nullable disable
    public class CommandCreateDto
    {
        [Required]
        public string HowTo { get; set; }
        [Required]
        public string CommandLine { get; set; }
        [Required]
        public int PlatformId { get; set; }
    }
}