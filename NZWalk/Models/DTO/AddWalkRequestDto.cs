using System.ComponentModel.DataAnnotations;

namespace NZWalk.Models.DTO
{
    public class AddWalkRequestDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]

        public double LengthInKm { get; set; }
        [Required]

        public String? ImageUrl { get; set; }
        [Required]
        public Guid DifficultyId { get; set; }
        [Required]

        public Guid RegionId { get; set; }
    }
}
