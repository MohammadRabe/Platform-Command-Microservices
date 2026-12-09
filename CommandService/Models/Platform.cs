using System.ComponentModel.DataAnnotations;
# nullable disable
namespace CommandService.Models
{
    public class Platform
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }

        [Required]
        public int ExternalId { get; set; }

        public ICollection<Command> Commands { get; set; } = new List<Command>();
    }
}